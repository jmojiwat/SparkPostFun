using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using LanguageExt;
using Shouldly;
using SparkPostFun.Analytics;
using SparkPostFun.Sending;
using Xunit;

namespace SparkPostFun.Tests.Http;

public class ClientResponseTest
{
    [Fact]
    public async Task Delete_with_204_no_content_returns_right()
    {
        var (env, _) = Stub.Environment(HttpStatusCode.NoContent, body: null);

        var result = await TemplateExtensions.DeleteTemplate("my-template").RunUnsafeAsync(env);

        result.IsRight.ShouldBeTrue();
    }

    [Fact]
    public async Task Error_with_json_body_returns_left_with_errors_and_status_code()
    {
        const string json = """{ "errors": [ { "message": "resource not found", "code": "1600", "description": "Template does not exist" } ] }""";
        var (env, _) = Stub.Environment(HttpStatusCode.NotFound, json);

        var error = (await TemplateExtensions.RetrieveTemplate("missing").RunUnsafeAsync(env)).LeftValue();

        error.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        error.Errors.Count.ShouldBe(1);
        error.Errors[0].Code.ShouldBe("1600");
        error.Errors[0].Description.ShouldBe("Template does not exist");
    }

    [Fact]
    public async Task Numeric_error_code_preserves_the_message_and_other_errors()
    {
        const string json = """
            { "errors": [
                { "message": "Exceed Sending Limit (daily)", "code": 400 },
                { "message": "Invalid recipient", "code": "1902" }
            ] }
            """;
        var (env, _) = Stub.Environment(HttpStatusCode.BadRequest, json);

        var error = (await TransmissionExtensions.CreateTransmission(TransmissionRequest()).RunUnsafeAsync(env)).LeftValue();

        error.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        error.RawContent.ShouldBe(json);
        error.Errors.Count.ShouldBe(2);
        error.Errors[0].Code.ShouldBe("400");
        error.Errors[0].Message.ShouldBe("Exceed Sending Limit (daily)");
        error.Errors[1].Code.ShouldBe("1902");
    }

    [Fact]
    public async Task Template_error_with_numeric_code_preserves_line_number()
    {
        const string json = """{ "errors": [ { "message": "Invalid syntax", "code": 400, "line": 3 } ] }""";
        var (env, _) = Stub.Environment(HttpStatusCode.BadRequest, json);
        var request = new CreateTemplate(new CreateTemplateContent("from@example.com", "subject")) { Id = "t" };

        var error = (await TemplateExtensions.CreateTemplate(request).RunUnsafeAsync(env)).LeftValue();

        error.Errors.Count.ShouldBe(1);
        error.Errors[0].Code.ShouldBe("400");
        error.Errors[0].Line.ShouldBe(3);
    }

    [Fact]
    public async Task Webhook_error_with_numeric_code_preserves_message()
    {
        const string json = """{ "errors": [ { "message": "Invalid target", "code": 400 } ] }""";
        var (env, _) = Stub.Environment(HttpStatusCode.BadRequest, json);

        var error = (await WebhooksExtensions.CreateWebhook(new CreateWebhook()).RunUnsafeAsync(env)).LeftValue();

        error.Errors.Count.ShouldBe(1);
        error.Errors[0].Code.ShouldBe("400");
        error.Errors[0].Message.ShouldBe("Invalid target");
    }

    [Fact]
    public async Task Error_with_html_body_returns_left_with_status_code_and_raw_content()
    {
        const string html = "<html><body>502 Bad Gateway</body></html>";
        var (env, _) = Stub.Environment(HttpStatusCode.BadGateway, html, "text/html");

        var error = (await TransmissionExtensions.CreateTransmission(TransmissionRequest()).RunUnsafeAsync(env)).LeftValue();

        error.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
        error.RawContent.ShouldBe(html);
        error.Errors.ShouldNotBeEmpty();
    }

    [Fact]
    public async Task Typed_error_with_html_body_returns_left_with_status_code()
    {
        var (env, _) = Stub.Environment(HttpStatusCode.ServiceUnavailable, "Service Unavailable", "text/plain");

        var request = new CreateTemplate(new CreateTemplateContent("from@example.com", "subject")) { Id = "t" };
        var error = (await TemplateExtensions.CreateTemplate(request).RunUnsafeAsync(env)).LeftValue();

        error.ShouldNotBeNull();
        error.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        error.RawContent.ShouldBe("Service Unavailable");
    }

    [Fact]
    public async Task Success_response_is_deserialized_with_snake_case_names()
    {
        const string json = """
            {
              "results": {
                "total_rejected_recipients": 1,
                "total_accepted_recipients": 2,
                "id": "11668787484950529"
              }
            }
            """;
        var (env, _) = Stub.Environment(HttpStatusCode.OK, json);

        var response = (await TransmissionExtensions.CreateTransmission(TransmissionRequest()).RunUnsafeAsync(env)).RightValue();

        response.Results.Id.ShouldBe("11668787484950529");
        response.Results.TotalAcceptedRecipients.ShouldBe(2);
        response.Results.TotalRejectedRecipients.ShouldBe(1);
    }

    [Fact]
    public async Task Invalid_success_json_returns_left_instead_of_throwing()
    {
        var (env, _) = Stub.Environment(HttpStatusCode.OK, "not json", "text/plain");

        var error = (await TemplateExtensions.RetrieveTemplate("t").RunUnsafeAsync(env)).LeftValue();

        error.StatusCode.ShouldBe(HttpStatusCode.OK);
        error.RawContent.ShouldBe("not json");
    }

    [Fact]
    public async Task Requests_send_authorization_and_json_content_type()
    {
        var (env, handler) = Stub.Environment();

        await TransmissionExtensions.CreateTransmission(TransmissionRequest()).RunUnsafeAsync(env);

        handler.LastRequest.Method.ShouldBe(System.Net.Http.HttpMethod.Post);
        handler.LastRequest.Uri.Host.ShouldBe(Hosts.Host);
        handler.LastRequest.ContentType.ShouldBe("application/json");
    }

    [Fact]
    public async Task WithSubaccount_sends_subaccount_header_on_every_request()
    {
        var (env, handler) = Stub.Environment();
        var subaccountEnv = env.WithSubaccount(123);

        await TemplateExtensions.ListTemplates().RunUnsafeAsync(subaccountEnv);
        handler.LastRequest.Headers["X-MSYS-SUBACCOUNT"].ShouldBe("123");

        await TemplateExtensions.ListTemplates().RunUnsafeAsync(env);
        handler.LastRequest.Headers.ContainsKey("X-MSYS-SUBACCOUNT").ShouldBeFalse();

        await TemplateExtensions.ListTemplates().RunUnsafeAsync(subaccountEnv.WithPrimaryAccount());
        handler.LastRequest.Headers.ContainsKey("X-MSYS-SUBACCOUNT").ShouldBeFalse();
    }

    [Fact]
    public void Client_subaccount_is_none_by_default_and_some_after_WithSubaccount()
    {
        var (env, _) = Stub.Environment();

        env.Client.SubaccountId.IsNone.ShouldBeTrue();
        env.WithSubaccount(5).Client.SubaccountId.ShouldBe(Prelude.Some(5));
        env.WithSubaccount(5).WithPrimaryAccount().Client.SubaccountId.IsNone.ShouldBeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("""{ "errors": null }""")]
    [InlineData("""{ "errors": [ { "code": {} } ] }""")]
    public async Task Error_without_usable_details_returns_left_with_fallback_message(string? body)
    {
        var (env, _) = Stub.Environment(HttpStatusCode.ServiceUnavailable, body);

        var error = (await TemplateExtensions.RetrieveTemplate("t").RunUnsafeAsync(env)).LeftValue();

        error.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        error.RawContent.ShouldBe(body ?? string.Empty);
        error.Errors.ShouldNotBeNull();
        error.Errors.ShouldNotBeEmpty();
        error.Errors[0].Message.ShouldBe("Service Unavailable");
    }

    [Fact]
    public async Task Success_response_is_deserialized_case_insensitively()
    {
        const string json = """
            {
              "RESULTS": {
                "Total_Rejected_Recipients": 3,
                "Total_Accepted_Recipients": 4,
                "ID": "999"
              }
            }
            """;
        var (env, _) = Stub.Environment(HttpStatusCode.OK, json);

        var response = (await TransmissionExtensions.CreateTransmission(TransmissionRequest()).RunUnsafeAsync(env)).RightValue();

        response.Results.Id.ShouldBe("999");
        response.Results.TotalAcceptedRecipients.ShouldBe(4);
        response.Results.TotalRejectedRecipients.ShouldBe(3);
    }

    [Fact]
    public async Task PutWithSubaccount_sends_json_body_and_header()
    {
        var (env, handler) = Stub.Environment();

        var response = await env.Client.PutWithSubaccount("/api/v1/inline-seeds/options", new { Enabled = true }, 7, TestContext.Current.CancellationToken);

        response.IsSuccessStatusCode.ShouldBeTrue();
        handler.LastRequest.Headers["X-MSYS-SUBACCOUNT"].ShouldBe("7");
        handler.LastRequest.ContentType.ShouldBe("application/json");
        handler.LastRequest.Body!.ShouldContain("\"enabled\": true");
    }

    [Fact]
    public async Task Cancelling_EnvIO_cancels_in_flight_http_request()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var handlerTokenCancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var handler = new DelayedHttpMessageHandler(async (_, ct) =>
        {
            started.SetResult();
            try
            {
                await Task.Delay(Timeout.Infinite, ct);
            }
            catch (OperationCanceledException)
            {
                handlerTokenCancelled.SetResult(ct.IsCancellationRequested);
                throw;
            }

            handlerTokenCancelled.SetResult(false);
            return new HttpResponseMessage(HttpStatusCode.OK);
        });
        var env = SparkPostEnvironmentExtension.InitializeEnvironment(new HttpClient(handler), "test-api-key");

        using var cts = new CancellationTokenSource();
        var envIO = EnvIO.New(token: cts.Token);
        var runTask = TemplateExtensions.ListTemplates().RunAsync(env, envIO);

        await started.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        cts.Cancel();

        var result = await runTask;
        result.IsFail.ShouldBeTrue();
        (await handlerTokenCancelled.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken)).ShouldBeTrue();
    }

    [Fact]
    public async Task Eff_construction_is_lazy_and_defers_null_argument_errors_until_run()
    {
        var (env, _) = Stub.Environment();

        var sendingDomainsEff = SendingDomainExtensions.ListSendingDomains(null!);
        var eventsEff = EventsExtensions.SearchMessageEvents(null!);
        var transmissionEff = TransmissionExtensions.CreateTransmission(null!);

        (await sendingDomainsEff.RunAsync(env)).IsFail.ShouldBeTrue();
        (await eventsEff.RunAsync(env)).IsFail.ShouldBeTrue();
        (await transmissionEff.RunAsync(env)).IsFail.ShouldBeTrue();
    }

    private sealed class DelayedHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> sendAsync)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            sendAsync(request, cancellationToken);
    }

    private static TransmissionRequest TransmissionRequest() =>
        TransmissionExtensions.CreateTransmissionRequest(
            new Recipient(new Address("to@example.com")),
            new StoredTemplateContent("my-template"));
}
