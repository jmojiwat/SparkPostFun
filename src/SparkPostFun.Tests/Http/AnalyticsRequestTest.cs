using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using LanguageExt;
using Shouldly;
using SparkPostFun.Analytics;
using Xunit;

namespace SparkPostFun.Tests.Http;

public class AnalyticsRequestTest
{
    // Events

    [Fact]
    public async Task SearchMessageEvents_serializes_lists_as_comma_separated_values()
    {
        var (env, handler) = Stub.Environment();
        var filter = new SearchMessageEventsFilter
        {
            From = new DateTime(2026, 1, 1, 8, 30, 0),
            Recipients = new List<string> { "a@example.com", "b@example.com" },
            Events = new List<string> { "bounce", "delivery" },
            Subaccounts = new List<string> { "0", "1" }
        };

        await EventsExtensions.SearchMessageEvents(filter).RunUnsafeAsync(env);

        var query = HttpUtility.ParseQueryString(handler.LastRequest.Uri.Query);
        handler.LastRequest.Uri.AbsolutePath.ShouldBe("/api/v1/events/message");
        query["from"].ShouldBe("2026-01-01T08:30:00");
        query["recipients"].ShouldBe("a@example.com,b@example.com");
        query["events"].ShouldBe("bounce,delivery");
        query["subaccounts"].ShouldBe("0,1");
        query["event_ids"].ShouldBeNull();
    }

    [Fact]
    public async Task SearchMessageEvents_with_empty_filter_has_no_query_string()
    {
        var (env, handler) = Stub.Environment();

        await EventsExtensions.SearchMessageEvents(new SearchMessageEventsFilter()).RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/events/message");
    }

    [Fact]
    public async Task SearchIngestEvents_maps_event_ids_batch_ids_and_lowercase_retryable()
    {
        var (env, handler) = Stub.Environment();
        var filter = new SearchIngestEventsFilter
        {
            Events = new List<string> { "success" },
            EventIds = new List<string> { "e1", "e2" },
            BatchIds = new List<string> { "b1", "b2" },
            Retryable = true
        };

        await EventsExtensions.SearchIngestEvents(filter).RunUnsafeAsync(env);

        var query = HttpUtility.ParseQueryString(handler.LastRequest.Uri.Query);
        handler.LastRequest.Uri.AbsolutePath.ShouldBe("/api/v1/events/ingest");
        query["events"].ShouldBe("success");
        query["event_ids"].ShouldBe("e1,e2");
        query["batch_ids"].ShouldBe("b1,b2");
        query["retryable"].ShouldBe("true");
    }

    [Fact]
    public async Task EventsSamples_encodes_events_query_value()
    {
        var (env, handler) = Stub.Environment();

        await EventsExtensions.EventsSamples("bounce,out of band").RunUnsafeAsync(env);

        handler.LastRequest.Uri.AbsolutePath.ShouldBe("/api/v1/events/message/samples");
        handler.LastRequest.Uri.Query.ShouldBe("?events=bounce%2Cout+of+band");
    }

    [Fact]
    public async Task RetrievePage_with_empty_filter_has_no_query_string()
    {
        var (env, handler) = Stub.Environment();

        await EventsExtensions.RetrievePage(new PageFilter()).RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/events/message");
    }

    // Metrics

    [Fact]
    public async Task MetricsSummary_returns_MetricsSummaryResponse_and_formats_metrics_and_single_domains()
    {
        var (env, handler) = Stub.Environment(body: """{ "results": [ { "count_targeted": 10 } ] }""");
        var from = new DateTime(2026, 2, 1, 0, 0, 0);
        var metrics = new List<Metric> { Metric.CountAccepted, Metric.CountDelieveredFirst, Metric.TotalMessageVolume };
        var filter = new MetricsSummaryFilter
        {
            Domains = new List<string> { "example.com", "other.com" }
        };

        var response = (await MetricsExtensions.MetricsSummary(from, metrics, filter).RunUnsafeAsync(env)).RightValue();

        response.ShouldBeOfType<MetricsSummaryResponse>();
        response.Results[0].CountTargeted.ShouldBe(10);
        var query = HttpUtility.ParseQueryString(handler.LastRequest.Uri.Query);
        handler.LastRequest.Uri.AbsolutePath.ShouldBe("/api/v1/metrics/deliverability");
        query["from"].ShouldBe("2026-02-01T00:00:00");
        query["metrics"].ShouldBe("count_accepted,count_delivered_first,total_msg_volume");
        query.GetValues("domains").ShouldBe(new[] { "example.com,other.com" });
        query["subaccounts"].ShouldBeNull();
    }

    [Fact]
    public async Task DeliveriesByAttempt_and_EngagementDetails_serialize_list_filters()
    {
        var (env, handler) = Stub.Environment();
        var from = new DateTime(2026, 2, 1, 0, 0, 0);

        await MetricsExtensions.DeliveriesByAttempt(from, new DeliveriesByAttemptFilter
        {
            Bindings = new List<string> { "bind1", "bind2" },
            Timezone = null
        }).RunUnsafeAsync(env);
        var attemptQuery = HttpUtility.ParseQueryString(handler.LastRequest.Uri.Query);
        attemptQuery["bindings"].ShouldBe("bind1,bind2");
        attemptQuery["timezone"].ShouldBeNull();

        await MetricsExtensions.EngagementDetails(from, new List<Metric> { Metric.CountClicked }, new EngagementDetailsFilter
        {
            Campaigns = new List<string> { "c1", "c2" }
        }).RunUnsafeAsync(env);
        var engQuery = HttpUtility.ParseQueryString(handler.LastRequest.Uri.Query);
        engQuery["metrics"].ShouldBe("count_clicked");
        engQuery["campaigns"].ShouldBe("c1,c2");
    }

    [Fact]
    public async Task InboxRateMetrics_formats_enums_as_snake_case()
    {
        var (env, handler) = Stub.Environment();
        var from = new DateTime(2026, 2, 1, 0, 0, 0);

        await MetricsExtensions.InboxRateMetrics(from, new InboxRateFilter
        {
            IndustryCategory = IndustryCategory.FoodBeverageService,
            MailboxProvider = MailboxProvider.VerizonMediaGroup
        }).RunUnsafeAsync(env);

        var query = HttpUtility.ParseQueryString(handler.LastRequest.Uri.Query);
        query["industry_category"].ShouldBe("food_beverage_service");
        query["mailbox_provider"].ShouldBe("verizon_media_group");
    }

    [Fact]
    public async Task MetricsFilter_with_no_values_has_no_query_string()
    {
        var (env, handler) = Stub.Environment();

        await MetricsExtensions.CampaignsMetrics(new MetricsFilter { Timezone = null }).RunUnsafeAsync(env);

        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/metrics/campaigns");
    }

    // Automatic Inline Seeding

    [Fact]
    public async Task AutomaticInlineSeeding_functions_use_expected_paths_and_headers()
    {
        var (env, handler) = Stub.Environment(HttpStatusCode.OK, "{}");

        await AutomaticInlineSeedingExtensions.UpdateSeedConfig(new SeedConfig()).RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Put);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/inline-seeds/config");

        await AutomaticInlineSeedingExtensions.CheckCampaignStatus("camp 1", "a/b.example.com").RunUnsafeAsync(env);
        handler.LastRequest.Uri.AbsolutePath.ShouldBe("/api/v1/inline-seeds/status");
        handler.LastRequest.Uri.Query.ShouldBe("?id=camp+1&sending_domain=a%2Fb.example.com");

        await AutomaticInlineSeedingExtensions.GetSubaccountOptions(9).RunUnsafeAsync(env);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/inline-seeds/options");
        handler.LastRequest.Headers["X-MSYS-SUBACCOUNT"].ShouldBe("9");

        await AutomaticInlineSeedingExtensions.UpdateSubaccountOptions(true, 9).RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Put);
        handler.LastRequest.Headers["X-MSYS-SUBACCOUNT"].ShouldBe("9");
    }

    // Seed List

    [Fact]
    public async Task SeedList_functions_use_expected_paths_and_subaccount_header()
    {
        var (env, handler) = Stub.Environment();

        await SeedListExtensions.RetrieveSeedList().RunUnsafeAsync(env);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/seeds");
        handler.LastRequest.Headers.ContainsKey("X-MSYS-SUBACCOUNT").ShouldBeFalse();

        await SeedListExtensions.RetrieveSubaccountSeedList(12).RunUnsafeAsync(env);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/seeds");
        handler.LastRequest.Headers["X-MSYS-SUBACCOUNT"].ShouldBe("12");
    }

    // Webhooks

    [Fact]
    public async Task Webhooks_functions_encode_query_parameters()
    {
        var (env, handler) = Stub.Environment();
        var id = Guid.Parse("11111111-2222-3333-4444-555555555555");

        await WebhooksExtensions.ListWebhooks("America/New York").RunUnsafeAsync(env);
        handler.LastRequest.Uri.AbsolutePath.ShouldBe("/api/v1/webhooks");
        handler.LastRequest.Uri.Query.ShouldBe("?timezone=America%2FNew+York");

        await WebhooksExtensions.RetrieveBatchStatusInformation(id, 25).RunUnsafeAsync(env);
        handler.LastRequest.PathAndQuery.ShouldBe($"/api/v1/webhooks/{id}/batch-status?limit=25");
    }
}
