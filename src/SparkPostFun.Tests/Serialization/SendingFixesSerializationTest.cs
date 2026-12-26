using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Shouldly;
using SparkPostFun.Infrastructure;
using SparkPostFun.Sending;
using Xunit;

namespace SparkPostFun.Tests.Serialization;

/// <summary>
/// Regression tests for the Sending section review fixes.
/// </summary>
public class SendingFixesSerializationTest
{
    private static readonly JsonSerializerOptions Options = JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions();

    [Fact]
    public void TransmissionOptions_serializes_skip_suppression()
    {
        var json = JsonSerializer.Serialize(new TransmissionOptions { SkipSuppression = true }, Options);

        var obj = JsonSerializer.Deserialize<JsonElement>(json);
        obj.GetProperty("skip_suppression").GetBoolean().ShouldBeTrue();
        obj.TryGetProperty("skip_supression", out _).ShouldBeFalse();
    }

    [Fact]
    public void TransmissionOptions_serializes_start_time_without_fractional_seconds()
    {
        var startTime = new DateTimeOffset(2026, 11, 3, 9, 30, 15, 123, TimeSpan.FromHours(8));

        var json = JsonSerializer.Serialize(new TransmissionOptions { StartTime = startTime }, Options);

        var obj = JsonSerializer.Deserialize<JsonElement>(json);
        obj.GetProperty("start_time").GetString().ShouldBe("2026-11-03T09:30:15+08:00");
    }

    [Fact]
    public void TransmissionOptions_without_start_time_omits_it()
    {
        var json = JsonSerializer.Serialize(new TransmissionOptions { Sandbox = true }, Options);

        json.ShouldNotContain("start_time");
    }

    [Fact]
    public void Recipient_WithSubstitutionData_sets_substitution_data()
    {
        var data = new Dictionary<string, object> { ["name"] = "Natalie" };

        var recipient = new Recipient(new Address("a@example.com")).WithSubstitutionData(data);

        recipient.SubstitutionData.ShouldBe(data);
        recipient.Metadata.ShouldBeNull();
    }

    [Fact]
    public void HandleCcAndBccRecipients_does_not_mutate_callers_headers()
    {
        var headers = new Dictionary<string, string> { ["X-Custom"] = "1" };
        var content = new InlineContent("from@example.com", "subject") { Headers = headers };
        var recipients = new List<Recipient>
        {
            new(new Address("to@example.com")),
            new(new Address("cc@example.com")) { Type = RecipientType.Cc }
        };

        var request = TransmissionExtensions.HandleCcAndBccRecipients(new TransmissionRequest(recipients, content));

        headers.Count.ShouldBe(1);
        headers.ContainsKey("CC").ShouldBeFalse();
        var sentContent = (InlineContent)request.Content;
        sentContent.Headers!["CC"].ShouldBe("cc@example.com");
        sentContent.Headers["X-Custom"].ShouldBe("1");
    }

    [Fact]
    public void HandleCcAndBccRecipients_keeps_explicit_cc_header()
    {
        var content = new InlineContent("from@example.com", "subject")
        {
            Headers = new Dictionary<string, string> { ["CC"] = "Someone <cc@example.com>" }
        };
        var recipients = new List<Recipient>
        {
            new(new Address("to@example.com")),
            new(new Address("cc@example.com")) { Type = RecipientType.Cc }
        };

        var request = TransmissionExtensions.HandleCcAndBccRecipients(new TransmissionRequest(recipients, content));

        ((InlineContent)request.Content).Headers!["CC"].ShouldBe("Someone <cc@example.com>");
    }

    [Fact]
    public void HandleCcAndBccRecipients_without_to_recipient_omits_header_to()
    {
        var recipients = new List<Recipient>
        {
            new(new Address("bcc@example.com")) { Type = RecipientType.Bcc }
        };

        var request = TransmissionExtensions.HandleCcAndBccRecipients(
            new TransmissionRequest(recipients, new StoredTemplateContent("t")));

        var json = JsonSerializer.Serialize(request, Options);
        json.ShouldNotContain("header_to");
        json.ShouldNotContain("\"null\"");
    }

    [Fact]
    public void HandleCcAndBccRecipients_sets_header_to_for_bcc_with_stored_template()
    {
        var recipients = new List<Recipient>
        {
            new(new Address("to@example.com")),
            new(new Address("bcc@example.com")) { Type = RecipientType.Bcc }
        };

        var request = TransmissionExtensions.HandleCcAndBccRecipients(
            new TransmissionRequest(recipients, new StoredTemplateContent("t")));

        var sent = ((IEnumerable<Recipient>)request.Recipients).ToList();
        sent.Count.ShouldBe(2);
        sent[1].Address.HeaderTo.ShouldBe("to@example.com");
    }

    [Fact]
    public void TemplateOptions_omits_unset_flags()
    {
        var json = JsonSerializer.Serialize(new TemplateOptions { Transactional = true }, Options);

        var obj = JsonSerializer.Deserialize<JsonElement>(json);
        obj.GetProperty("transactional").GetBoolean().ShouldBeTrue();
        obj.TryGetProperty("open_tracking", out _).ShouldBeFalse();
        obj.TryGetProperty("click_tracking", out _).ShouldBeFalse();
    }

    [Fact]
    public void RetrieveTemplate_response_with_subaccount_id_deserializes()
    {
        const string json = """
            {
              "results": {
                "id": "summer_sale",
                "name": "Summer Sale!",
                "published": true,
                "subaccount_id": 101,
                "shared_with_subaccounts": false,
                "options": { "open_tracking": true },
                "content": { "from": { "email": "marketing@bounces.company.example", "name": "Example Company Marketing" }, "subject": "s" }
              }
            }
            """;

        var response = JsonSerializer.Deserialize<RetrieveTemplateResponse>(json, Options);

        response!.Results.SubaccountId.ShouldBe(101);
        response.Results.Options.OpenTracking.ShouldBe(true);
        response.Results.Options.ClickTracking.ShouldBeNull();
        TemplateExtensions.ParseTemplateContentFrom(response.Results.Content).Name.ShouldBe("Example Company Marketing");
    }

    [Fact]
    public void ListTemplates_response_accepts_plural_shared_with_subaccounts()
    {
        const string json = """{ "results": [ { "id": "a", "shared_with_subaccounts": true, "subaccount_id": 5 } ] }""";

        var response = JsonSerializer.Deserialize<ListTemplatesResponse>(json, Options);

        response!.Results[0].SharedWithSubaccounts.ShouldBeTrue();
        response.Results[0].SubaccountId.ShouldBe(5);
    }

    [Fact]
    public void PreviewInlineTemplate_response_with_object_from_deserializes()
    {
        const string json = """
            {
              "results": {
                "from": { "email": "sandbox@sparkpostbox.com", "name": "Sandbox" },
                "subject": "Summer deals for Natalie",
                "html": "<b>Check out these deals Natalie!</b>"
              }
            }
            """;

        var response = JsonSerializer.Deserialize<PreviewInlineTemplateResponse>(json, Options);

        response!.Results.Subject.ShouldBe("Summer deals for Natalie");
        TemplateExtensions.ParseTemplateContentFrom(response.Results).Email.ShouldBe("sandbox@sparkpostbox.com");
    }

    [Fact]
    public void ParseTemplateContentFrom_with_json_string_returns_sender()
    {
        var content = JsonSerializer.Deserialize<TemplateContent>("""{ "from": "a@example.com" }""", Options);

        TemplateExtensions.ParseTemplateContentFrom(content!).Email.ShouldBe("a@example.com");
    }

    [Theory]
    [InlineData("Manually Added", SuppressionSource.ManuallyAdded)]
    [InlineData("Spam Complaint", SuppressionSource.SpamComplaint)]
    [InlineData("List Unsubscribe", SuppressionSource.ListUnsubscribe)]
    [InlineData("Bounce Rule", SuppressionSource.BounceRule)]
    [InlineData("Unsubscribe Link", SuppressionSource.UnsubscribeLink)]
    [InlineData("Compliance", SuppressionSource.Compliance)]
    public void Suppression_source_deserializes_sparkpost_names(string source, SuppressionSource expected)
    {
        var json = $$"""
            {
              "recipient": "a@example.com",
              "type": "non_transactional",
              "source": "{{source}}",
              "created": "2026-01-01T12:00:00+00:00",
              "updated": "2026-01-02T12:00:00+00:00"
            }
            """;

        var suppression = JsonSerializer.Deserialize<Suppression>(json, Options);

        suppression!.Source.ShouldBe(expected);
        suppression.Type.ShouldBe(SuppressionType.NonTransactional);
    }

    [Fact]
    public void CreateAbTest_and_UpdateAbTest_serialize_timestamps_without_fractional_seconds()
    {
        var startTime = new DateTimeOffset(2026, 11, 3, 9, 30, 15, 456, TimeSpan.FromHours(8));
        var endTime = new DateTimeOffset(2026, 11, 4, 10, 0, 0, 789, TimeSpan.Zero);

        var createRequest = new CreateAbTest(
            "Test",
            new AbTestingTemplate("default"),
            new List<AbTestingTemplate>(),
            SparkPostFun.Sending.Metric.CountUniqueClicked,
            AudienceSelection.Percent,
            TestMode.Bayesian,
            startTime)
        {
            EndTime = endTime
        };

        var createObj = JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(createRequest, Options));
        createObj.GetProperty("start_time").GetString().ShouldBe("2026-11-03T09:30:15+08:00");
        createObj.GetProperty("end_time").GetString().ShouldBe("2026-11-04T10:00:00+00:00");

        var updateRequest = new UpdateAbTest
        {
            StartTime = startTime,
            EndTime = endTime
        };

        var updateObj = JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(updateRequest, Options));
        updateObj.GetProperty("start_time").GetString().ShouldBe("2026-11-03T09:30:15+08:00");
        updateObj.GetProperty("end_time").GetString().ShouldBe("2026-11-04T10:00:00+00:00");
    }

    [Fact]
    public void Query_values_use_sparkpost_names()
    {
        NameValueCollectionExtensions.ToApiValue(SuppressionSource.ManuallyAdded).ShouldBe("Manually Added");
        NameValueCollectionExtensions.ToApiValue(SuppressionType.NonTransactional).ShouldBe("non_transactional");
        NameValueCollectionExtensions.ToApiValue(DkimStatus.Valid).ShouldBe("valid");
        NameValueCollectionExtensions.ToApiValue(true).ShouldBe("true");
    }
}
