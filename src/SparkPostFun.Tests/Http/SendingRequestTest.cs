using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using LanguageExt;
using Shouldly;
using SparkPostFun.Sending;
using Xunit;

namespace SparkPostFun.Tests.Http;

/// <summary>
/// Verifies the HTTP method, path and query string each Sending function produces.
/// </summary>
public class SendingRequestTest
{
    // Transmissions

    [Fact]
    public async Task CreateTransmission_posts_to_transmissions()
    {
        var (env, handler) = Stub.Environment();

        await TransmissionExtensions.CreateTransmission(Transmission()).RunUnsafeAsync(env);

        handler.LastRequest.Method.ShouldBe(HttpMethod.Post);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/transmissions/");
    }

    [Fact]
    public async Task CreateTransmission_with_maximum_recipient_errors_sends_num_rcpt_errors()
    {
        var (env, handler) = Stub.Environment();

        await TransmissionExtensions.CreateTransmission(Transmission(), 3).RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/transmissions?num_rcpt_errors=3");
    }

    [Fact]
    public async Task DeleteScheduledTransmissionsByCampaign_escapes_campaign_id()
    {
        var (env, handler) = Stub.Environment(HttpStatusCode.NoContent, null);

        var result = await TransmissionExtensions.DeleteScheduledTransmissionsByCampaign("summer sale&co").RunUnsafeAsync(env);

        result.IsRight.ShouldBeTrue();
        handler.LastRequest.Method.ShouldBe(HttpMethod.Delete);
        handler.LastRequest.Uri.Query.ShouldBe("?campaign_id=summer%20sale%26co");
    }

    // Templates

    [Fact]
    public async Task ListTemplates_without_filter_has_no_query_string()
    {
        var (env, handler) = Stub.Environment();

        await TemplateExtensions.ListTemplates().RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/templates");
    }

    [Fact]
    public async Task ListTemplates_sends_lower_case_booleans()
    {
        var (env, handler) = Stub.Environment();

        await TemplateExtensions.ListTemplates(true, false).RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/templates?draft=true&shared_with_subaccounts=false");
    }

    [Fact]
    public async Task RetrieveTemplate_with_draft_escapes_id_and_sends_lower_case_boolean()
    {
        var (env, handler) = Stub.Environment();

        await TemplateExtensions.RetrieveTemplate("a/b", true).RunUnsafeAsync(env);

        handler.LastRequest.Uri.AbsolutePath.ShouldBe("/api/v1/templates/a%2Fb");
        handler.LastRequest.Uri.Query.ShouldBe("?draft=true");
    }

    [Fact]
    public async Task PreviewTemplate_with_draft_sends_lower_case_boolean()
    {
        var (env, handler) = Stub.Environment(body: """{ "results": { "subject": "s" } }""");

        await TemplateExtensions.PreviewTemplate("t", new PreviewTemplate(), false).RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/templates/t/preview?draft=false");
    }

    [Fact]
    public async Task UpdatePublishedTemplate_updates_published_version()
    {
        var (env, handler) = Stub.Environment();

        await TemplateExtensions.UpdatePublishedTemplate("t", new UpdatePublishedTemplate()).RunUnsafeAsync(env);

        handler.LastRequest.Method.ShouldBe(HttpMethod.Put);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/templates/t?update_published=true");
    }

    [Fact]
    public async Task UpdateTemplateDraft_does_not_update_published_version()
    {
        var (env, handler) = Stub.Environment();

        await TemplateExtensions.UpdateTemplateDraft("t", new UpdateTemplate()).RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/templates/t");
    }

    [Fact]
    public async Task PublishTemplateDraft_sends_published_true()
    {
        var (env, handler) = Stub.Environment();

        await TemplateExtensions.PublishTemplateDraft("t").RunUnsafeAsync(env);

        handler.LastRequest.Body!.ShouldContain("\"published\": true");
    }

    // Sending domains

    [Fact]
    public async Task ListSendingDomains_sends_snake_case_enum_filters()
    {
        var (env, handler) = Stub.Environment();
        var filter = new SendingDomainsFilter
        {
            OwnershipVerified = true,
            DkimStatus = DkimStatus.Valid,
            ComplianceStatus = ComplianceStatus.Pending
        };

        await SendingDomainExtensions.ListSendingDomains(filter).RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/sending-domains?ownership_verified=true&dkim_status=valid&compliance_status=pending");
    }

    [Fact]
    public async Task ListSendingDomains_without_filter_has_no_query_string()
    {
        var (env, handler) = Stub.Environment();

        await SendingDomainExtensions.ListSendingDomains().RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/sending-domains");
    }

    [Fact]
    public async Task DkimKey_functions_use_expected_paths()
    {
        var (env, handler) = Stub.Environment(body: """{ "results": { "id": "rotate-2026" } }""");

        await SendingDomainExtensions.ListDkimKeys("example.com").RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Get);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/sending-domains/example.com/dkim-keys");

        await SendingDomainExtensions.CreateDkimKey("example.com", new CreateDkimKey("rotate-2026")).RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Post);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/sending-domains/example.com/dkim-keys");
        handler.LastRequest.Body!.ShouldContain("\"id\": \"rotate-2026\"");

        await SendingDomainExtensions.RetrieveDkimKey("example.com", "default").RunUnsafeAsync(env);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/sending-domains/example.com/dkim-keys/default");

        await SendingDomainExtensions.UpdateDkimKey("example.com", "rotate-2026", new UpdateDkimKey { Headers = "from:to" }).RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Put);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/sending-domains/example.com/dkim-keys/rotate-2026");

        await SendingDomainExtensions.VerifyDkimKey("example.com", "rotate-2026").RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Post);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/sending-domains/example.com/dkim-keys/rotate-2026/verify");

        await SendingDomainExtensions.DeleteDkimKey("example.com", "rotate-2026").RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Delete);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/sending-domains/example.com/dkim-keys/rotate-2026");
    }

    // Tracking domains

    [Fact]
    public async Task ListTrackingDomains_sends_filters_and_returns_tracking_domains()
    {
        const string json = """
            {
              "results": [
                {
                  "port": 443,
                  "domain": "click.example.com",
                  "secure": true,
                  "default": true,
                  "uses_managed_certificate": true,
                  "status": { "verified": true, "cname_status": "valid", "compliance_status": "valid", "tls_status": "valid" },
                  "subaccount_id": 2
                }
              ]
            }
            """;
        var (env, handler) = Stub.Environment(body: json);

        var response = (await TrackingDomainExtensions.ListTrackingDomains(true, new List<int> { 1, 2 }).RunUnsafeAsync(env)).RightValue();

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/tracking-domains?default=true&subaccounts=1%2C2");
        response.ShouldBeOfType<ListTrackingDomainsResponse>();
        response.Results[0].Domain.ShouldBe("click.example.com");
        response.Results[0].UsesManagedCertificate.ShouldBe(true);
        response.Results[0].Status!.TlsStatus.ShouldBe("valid");
        response.Results[0].SubaccountId.ShouldBe(2);
    }

    [Fact]
    public async Task CheckTrackingDomainCertificate_posts_and_reads_camel_case_result()
    {
        var (env, handler) = Stub.Environment(body: """{ "results": { "domain": "click.example.com", "supportsManagedCertificate": true } }""");

        var response = (await TrackingDomainExtensions.CheckTrackingDomainCertificate("click.example.com").RunUnsafeAsync(env)).RightValue();

        handler.LastRequest.Method.ShouldBe(HttpMethod.Post);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/tracking-domains/click.example.com/certificate/check");
        response.Results.SupportsManagedCertificate.ShouldBeTrue();
    }

    [Fact]
    public async Task EnableTrackingDomainCertificate_posts_to_enable()
    {
        var (env, handler) = Stub.Environment(body: """{ "results": { "message": "Certificate issuance initiated for click.example.com" } }""");

        var response = (await TrackingDomainExtensions.EnableTrackingDomainCertificate("click.example.com").RunUnsafeAsync(env)).RightValue();

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/tracking-domains/click.example.com/certificate/enable");
        response.Results.Message.ShouldStartWith("Certificate issuance initiated");
    }

    // A/B testing

    [Fact]
    public async Task RetrieveAbTest_with_version_sends_version_parameter()
    {
        var (env, handler) = Stub.Environment();

        await AbTestingExtensions.RetrieveAbTest("ab-1", 2).RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/ab-test/ab-1?version=2");
    }

    [Fact]
    public async Task ListAbTests_with_status_sends_lower_case_status()
    {
        var (env, handler) = Stub.Environment(body: """{ "results": [] }""");

        await AbTestingExtensions.ListAbTests(AbTestingStatus.Scheduled).RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/ab-test?status=scheduled");
    }

    [Fact]
    public async Task UpdateAbTestDraft_returns_draft_response()
    {
        var (env, handler) = Stub.Environment(body: """{ "results": { "id": "ab-1" } }""");

        var response = (await AbTestingExtensions.UpdateAbTestDraft("ab-1", new UpdateAbTest()).RunUnsafeAsync(env)).RightValue();

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/ab-test/draft/ab-1");
        response.Results!.Id.ShouldBe("ab-1");
    }

    // Recipient lists and validation

    [Fact]
    public async Task RetrieveRecipientList_sends_lower_case_show_recipients()
    {
        var (env, handler) = Stub.Environment();

        await RecipientListExtensions.RetrieveRecipientList("list 1", true).RunUnsafeAsync(env);

        handler.LastRequest.Uri.AbsolutePath.ShouldBe("/api/v1/recipient-lists/list%201");
        handler.LastRequest.Uri.Query.ShouldBe("?show_recipients=true");
    }

    [Fact]
    public async Task EmailAddressValidation_escapes_address_and_reads_free_text_reason()
    {
        const string json = """
            {
              "results": {
                "valid": false,
                "result": "undeliverable",
                "reason": "Mailbox Does Not Exist",
                "is_role": false,
                "is_disposable": false,
                "is_free": true,
                "delivery_confidence": 0
              }
            }
            """;
        var (env, handler) = Stub.Environment(body: json);

        var response = (await RecipientValidationExtensions.EmailAddressValidation("jo+test@example.com").RunUnsafeAsync(env)).RightValue();

        handler.LastRequest.Uri.AbsolutePath.ShouldBe("/api/v1/recipient-validation/single/jo%2Btest%40example.com");
        response.Results.Result.ShouldBe(RecipientValidationResult.Undeliverable);
        response.Results.Reason.ShouldBe("Mailbox Does Not Exist");
        response.Results.IsFree.ShouldBeTrue();
    }

    // Suppression list

    [Fact]
    public async Task SearchSuppressions_sends_expected_query()
    {
        var (env, handler) = Stub.Environment(body: """{ "results": [], "links": [], "total_count": 0 }""");
        var filter = new SearchSuppressionsFilter
        {
            From = new DateTime(2026, 1, 1, 0, 0, 0),
            To = new DateTime(2026, 2, 1, 12, 30, 0),
            Sources = new List<SuppressionSource> { SuppressionSource.ManuallyAdded, SuppressionSource.SpamComplaint },
            Types = new List<SuppressionType> { SuppressionType.NonTransactional },
            PerPage = 100,
            Sort = SortOrder.Desc
        };

        await SuppressionListExtensions.SearchSuppressions(filter).RunUnsafeAsync(env);

        var query = System.Web.HttpUtility.ParseQueryString(handler.LastRequest.Uri.Query);
        query["from"].ShouldBe("2026-01-01T00:00:00");
        query["to"].ShouldBe("2026-02-01T12:30:00");
        query["sources"].ShouldBe("Manually Added,Spam Complaint");
        query["types"].ShouldBe("non_transactional");
        query["per_page"].ShouldBe("100");
        query["sort"].ShouldBe("desc");
    }

    [Fact]
    public async Task SearchSuppressions_with_empty_filter_has_no_query_string()
    {
        var (env, handler) = Stub.Environment(body: """{ "results": [], "links": [], "total_count": 0 }""");

        await SuppressionListExtensions.SearchSuppressions(new SearchSuppressionsFilter()).RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/suppression-list");
    }

    [Fact]
    public async Task RetrieveSuppression_escapes_recipient()
    {
        var (env, handler) = Stub.Environment(body: """{ "results": [], "links": [], "total_count": 0 }""");

        await SuppressionListExtensions.RetrieveSuppression("jo+test@example.com").RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/suppression-list/jo%2Btest%40example.com");
    }

    [Fact]
    public async Task RetrieveSuppression_with_subaccount_sends_header()
    {
        var (env, handler) = Stub.Environment(body: """{ "results": [], "links": [], "total_count": 0 }""");

        await SuppressionListExtensions.RetrieveSuppression("a@example.com", 42).RunUnsafeAsync(env);

        handler.LastRequest.Headers["X-MSYS-SUBACCOUNT"].ShouldBe("42");
    }

    [Fact]
    public async Task CreateOrUpdateSuppression_puts_type_without_recipient_in_body()
    {
        var (env, handler) = Stub.Environment(body: """{ "results": { "message": "Suppression List successfully updated" } }""");

        await SuppressionListExtensions.CreateOrUpdateSuppression("a@example.com",
            new CreateOrUpdateSuppression(SuppressionType.Transactional) { Description = "manual" }).RunUnsafeAsync(env);

        handler.LastRequest.Method.ShouldBe(HttpMethod.Put);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/suppression-list/a%40example.com");
        handler.LastRequest.Body!.ShouldContain("\"type\": \"transactional\"");
        handler.LastRequest.Body!.ShouldNotContain("recipient");
    }

    [Fact]
    public async Task DeleteSuppression_with_204_returns_right()
    {
        var (env, _) = Stub.Environment(HttpStatusCode.NoContent, null);

        var result = await SuppressionListExtensions.DeleteSuppression("a@example.com").RunUnsafeAsync(env);

        result.IsRight.ShouldBeTrue();
    }

    // Sending IPs, IP pools and snippets

    [Fact]
    public async Task ListSendingIps_reads_hostname()
    {
        const string json = """
            {
              "results": [
                {
                  "external_ip": "123.0.0.99",
                  "hostname": "mta472a.sparkpostmail.com",
                  "ip_pool": "default",
                  "customer_provided": false,
                  "auto_warmup_enabled": true,
                  "auto_warmup_stage": 5
                }
              ]
            }
            """;
        var (env, _) = Stub.Environment(body: json);

        var response = (await SendingIpExtensions.ListSendingIps().RunUnsafeAsync(env)).RightValue();

        response.Results[0].Hostname.ShouldBe("mta472a.sparkpostmail.com");
        response.Results[0].AutoWarmupStage.ShouldBe(5);
    }

    [Fact]
    public async Task RetrieveIpPool_escapes_id()
    {
        var (env, handler) = Stub.Environment();

        await IpPoolExtensions.RetrieveIpPool("my pool").RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/ip-pools/my%20pool");
    }

    [Fact]
    public async Task UpdateSnippet_uses_labs_path_and_omits_unset_sharing()
    {
        var (env, handler) = Stub.Environment();

        await SnippetExtensions.UpdateSnippet("footer", new UpdateSnippet { Name = "Footer" }).RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/labs/snippets/footer");
        handler.LastRequest.Body!.ShouldNotContain("shared_with_subaccounts");
    }

    private static TransmissionRequest Transmission() =>
        TransmissionExtensions.CreateTransmissionRequest(
            new Recipient(new Address("to@example.com")),
            new StoredTemplateContent("my-template"));
}
