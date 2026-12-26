using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Threading.Tasks;
using LanguageExt;
using SparkPostFun.Infrastructure;
using static LanguageExt.Prelude;

namespace SparkPostFun.Analytics;

public static class MetricsExtensions
{
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, AdvancedQueryJsonSchemaResponse>> AdvancedQueryJsonSchema()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, AdvancedQueryJsonSchemaResponse>>(
            (envIO, env) => env.Client.Get<AdvancedQueryJsonSchemaResponse>(($"/api/{env.Version}/metrics/deliverability/query-filters-schema"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DiscoverabilityLinksResponse>> DiscoverabilityLinks()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DiscoverabilityLinksResponse>>(
            (envIO, env) => env.Client.Get<DiscoverabilityLinksResponse>(($"/api/{env.Version}/metrics"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DiscoverabilityLinksResponse>> MetricsSummary(DateTime from, IList<Metric> metrics)
    {
        return MetricsSummary(from, metrics, new MetricsSummaryFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DiscoverabilityLinksResponse>> MetricsSummary(DateTime from, IList<Metric> metrics, MetricsSummaryFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DiscoverabilityLinksResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<DiscoverabilityLinksResponse>(($"/api/{env.Version}/metrics/deliverability?{queryString}"), envIO.Token);
            });
    }

    // todo: complete implementation
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsByRecipientDomainResponse>>
        MetricsByRecipientDomain(DateTime from, IList<Metric> metrics)
    {
        return MetricsByRecipientDomain(from, metrics, new AggregateMetricsFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsByRecipientDomainResponse>>
        MetricsByRecipientDomain(DateTime from, IList<Metric> metrics, AggregateMetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MetricsByRecipientDomainResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<MetricsByRecipientDomainResponse>(($"/api/{env.Version}/metrics/deliverability/domain?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsBySendingIpResponse>>
        MetricsBySendingIp(DateTime from, IList<Metric> metrics)
    {
        return MetricsBySendingIp(from, metrics, new AggregateMetricsFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsBySendingIpResponse>>
        MetricsBySendingIp(DateTime from, IList<Metric> metrics, AggregateMetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MetricsBySendingIpResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<MetricsBySendingIpResponse>(($"/api/{env.Version}/metrics/deliverability/sending-ip?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsByIpPoolResponse>> MetricsByIpPool(
        DateTime from, IList<Metric> metrics)
    {
        return MetricsByIpPool(from, metrics, new AggregateMetricsFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsByIpPoolResponse>> MetricsByIpPool(
        DateTime from, IList<Metric> metrics, AggregateMetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MetricsByIpPoolResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<MetricsByIpPoolResponse>(($"/api/{env.Version}/metrics/deliverability/ip-pool?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsBySendingDomainResponse>>
        MetricsBySendingDomain(DateTime from, IList<Metric> metrics)
    {
        return MetricsBySendingDomain(from, metrics, new AggregateMetricsFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsBySendingDomainResponse>>
        MetricsBySendingDomain(DateTime from, IList<Metric> metrics, AggregateMetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MetricsBySendingDomainResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<MetricsBySendingDomainResponse>(($"/api/{env.Version}/metrics/deliverability/sending-domain?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsBySubaccountResponse>>
        MetricsBySubaccount(DateTime from, IList<Metric> metrics)
    {
        return MetricsBySubaccount(from, metrics, new AggregateMetricsFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsBySubaccountResponse>>
        MetricsBySubaccount(DateTime from, IList<Metric> metrics, AggregateMetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MetricsBySubaccountResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<MetricsBySubaccountResponse>(($"/api/{env.Version}/metrics/deliverability/subaccount?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsByCampaignResponse>>
        MetricsByCampaign(DateTime from, IList<Metric> metrics, string sample)
    {
        return MetricsByCampaign(from, metrics, sample, new AggregateMetricsFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsByCampaignResponse>>
        MetricsByCampaign(DateTime from, IList<Metric> metrics, string sample, AggregateMetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MetricsByCampaignResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, sample, filter);
                return env.Client.Get<MetricsByCampaignResponse>(($"/api/{env.Version}/metrics/deliverability/campaign?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsByTemplateResponse>>
        MetricsByTemplate(DateTime from, IList<Metric> metrics)
    {
        return MetricsByTemplate(from, metrics, new AggregateMetricsFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsByTemplateResponse>>
        MetricsByTemplate(DateTime from, IList<Metric> metrics, AggregateMetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MetricsByTemplateResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<MetricsByTemplateResponse>(($"/api/{env.Version}/metrics/deliverability/template?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsBySubjectCampaignResponse>>
        MetricsBySubjectCampaign(DateTime from, IList<Metric> metrics)
    {
        return MetricsBySubjectCampaign(from, metrics, new AggregateMetricsFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsBySubjectCampaignResponse>>
        MetricsBySubjectCampaign(DateTime from, IList<Metric> metrics, AggregateMetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MetricsBySubjectCampaignResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<MetricsBySubjectCampaignResponse>(($"/api/{env.Version}/metrics/deliverability/subject-campaign?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsByWatchedDomainResponse>>
        MetricsByWatchedDomain(DateTime from, IList<Metric> metrics)
    {
        return MetricsByWatchedDomain(from, metrics, new AggregateMetricsFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsByWatchedDomainResponse>>
        MetricsByWatchedDomain(DateTime from, IList<Metric> metrics, AggregateMetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MetricsByWatchedDomainResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<MetricsByWatchedDomainResponse>(($"/api/{env.Version}/metrics/deliverability/watched-domain?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsByMailboxProviderResponse>>
        MetricsByMailboxProvider(DateTime from, IList<Metric> metrics)
    {
        return MetricsByMailboxProvider(from, metrics, new AggregateMetricsFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsByMailboxProviderResponse>>
        MetricsByMailboxProvider(DateTime from, IList<Metric> metrics, AggregateMetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MetricsByMailboxProviderResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<MetricsByMailboxProviderResponse>(($"/api/{env.Version}/metrics/deliverability/mailbox-provider?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsByMailboxProviderRegionResponse>>
        MetricsByMailboxProviderRegion(DateTime from, IList<Metric> metrics)
    {
        return MetricsByMailboxProviderRegion(from, metrics, new AggregateMetricsFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsByMailboxProviderRegionResponse>>
        MetricsByMailboxProviderRegion(DateTime from, IList<Metric> metrics, AggregateMetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MetricsByMailboxProviderRegionResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<MetricsByMailboxProviderRegionResponse>(($"/api/{env.Version}/metrics/deliverability/mailbox-provider-region?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, TimeSeriesMetricsResponse>>
        TimeSeriesMetrics(DateTime from, IList<Metric> metrics)
    {
        return TimeSeriesMetrics(from, metrics, new MetricsSummaryFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, TimeSeriesMetricsResponse>>
        TimeSeriesMetrics(DateTime from, IList<Metric> metrics, MetricsSummaryFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, TimeSeriesMetricsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<TimeSeriesMetricsResponse>(($"/api/{env.Version}/metrics/deliverability/time-series?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, BounceReasonMetricsResponse>>
        BounceReasonMetrics(DateTime from, IList<Metric> metrics)
    {
        return BounceReasonMetrics(from, metrics, new MetricsSummaryFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, BounceReasonMetricsResponse>>
        BounceReasonMetrics(DateTime from, IList<Metric> metrics, MetricsSummaryFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, BounceReasonMetricsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<BounceReasonMetricsResponse>(($"/api/{env.Version}/metrics/deliverability/bounce-reason?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, BounceReasonMetricsByDomainResponse>>
        BounceReasonMetricsByDomain(DateTime from, IList<Metric> metrics)
    {
        return BounceReasonMetricsByDomain(from, metrics, new MetricsSummaryFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, BounceReasonMetricsByDomainResponse>>
        BounceReasonMetricsByDomain(DateTime from, IList<Metric> metrics, MetricsSummaryFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, BounceReasonMetricsByDomainResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<BounceReasonMetricsByDomainResponse>(($"/api/{env.Version}/metrics/deliverability/bounce-reason/domain?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, BounceClassificationMetricsResponse>>
        BounceClasificationMetrics(DateTime from, IList<Metric> metrics)
    {
        return BounceClasificationMetrics(from, metrics, new MetricsSummaryFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, BounceClassificationMetricsResponse>>
        BounceClasificationMetrics(DateTime from, IList<Metric> metrics, MetricsSummaryFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, BounceClassificationMetricsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<BounceClassificationMetricsResponse>(($"/api/{env.Version}/metrics/deliverability/bounce-classification?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RejectionReasonMetricsResponse>>
        RejectionReasonMetrics(DateTime from, IList<Metric> metrics)
    {
        return RejectionReasonMetrics(from, metrics, new MetricsSummaryFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RejectionReasonMetricsResponse>>
        RejectionReasonMetrics(DateTime from, IList<Metric> metrics, MetricsSummaryFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RejectionReasonMetricsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<RejectionReasonMetricsResponse>(($"/api/{env.Version}/metrics/deliverability/rejection-reason?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RejectionReasonMetricsByDomainResponse>>
        RejectionReasonMetricsByDomain(DateTime from, IList<Metric> metrics)
    {
        return RejectionReasonMetricsByDomain(from, metrics, new MetricsSummaryFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RejectionReasonMetricsByDomainResponse>>
        RejectionReasonMetricsByDomain(DateTime from, IList<Metric> metrics, MetricsSummaryFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RejectionReasonMetricsByDomainResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<RejectionReasonMetricsByDomainResponse>(($"/api/{env.Version}/metrics/deliverability/rejection-reason/domain?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DelayReasonMetricsResponse>>
        DelayReasonMetrics(DateTime from, IList<Metric> metrics)
    {
        return DelayReasonMetrics(from, metrics, new MetricsSummaryFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DelayReasonMetricsResponse>>
        DelayReasonMetrics(DateTime from, IList<Metric> metrics, MetricsSummaryFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DelayReasonMetricsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<DelayReasonMetricsResponse>(($"/api/{env.Version}/metrics/deliverability/delay-reason?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DelayReasonMetricsByDomainResponse>>
        DelayReasonMetricsByDomain(DateTime from, IList<Metric> metrics)
    {
        return DelayReasonMetricsByDomain(from, metrics, new MetricsSummaryFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DelayReasonMetricsByDomainResponse>>
        DelayReasonMetricsByDomain(DateTime from, IList<Metric> metrics, MetricsSummaryFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DelayReasonMetricsByDomainResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<DelayReasonMetricsByDomainResponse>(($"/api/{env.Version}/metrics/deliverability/delay-reason/domain?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, EngagementDetailsResponse>>
        EngagementDetails(DateTime from, IList<Metric> metrics)
    {
        return EngagementDetails(from, metrics, new EngagementDetailsFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, EngagementDetailsResponse>>
        EngagementDetails(DateTime from, IList<Metric> metrics, EngagementDetailsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, EngagementDetailsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, metrics, filter);
                return env.Client.Get<EngagementDetailsResponse>(($"/api/{env.Version}/metrics/deliverability/link-name?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DeliveriesByAttemptResponse>>
        DeliveriesByAttempt(DateTime from)
    {
        return DeliveriesByAttempt(from, new DeliveriesByAttemptFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DeliveriesByAttemptResponse>>
        DeliveriesByAttempt(DateTime from, DeliveriesByAttemptFilter filter)
    {
        var queryString = ToQueryString(from, filter);
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DeliveriesByAttemptResponse>>(
            (envIO, env) => env.Client.Get<DeliveriesByAttemptResponse>(($"/api/{env.Version}/metrics/deliverability/attempt?{queryString}"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, IpPoolsMetricsResponse>> IpPoolsMetrics()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, IpPoolsMetricsResponse>>(
            (envIO, env) => env.Client.Get<IpPoolsMetricsResponse>(($"/api/{env.Version}/metrics/ip-pools"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, IpPoolsMetricsResponse>> IpPoolsMetrics(
        MetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, IpPoolsMetricsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(filter);
                return env.Client.Get<IpPoolsMetricsResponse>(($"/api/{env.Version}/metrics/ip-pools?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SendingIpsMetricsResponse>>
        SendingIpsMetrics()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SendingIpsMetricsResponse>>(
            (envIO, env) => env.Client.Get<SendingIpsMetricsResponse>(($"/api/{env.Version}/metrics/sending-ips"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SendingIpsMetricsResponse>>
        SendingIpsMetrics(MetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SendingIpsMetricsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(filter);
                return env.Client.Get<SendingIpsMetricsResponse>(($"/api/{env.Version}/metrics/sending-ips?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MailboxProviderRegionsMetricsResponse>>
        MailboxProviderRegionsMetrics()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MailboxProviderRegionsMetricsResponse>>(
            (envIO, env) => env.Client.Get<MailboxProviderRegionsMetricsResponse>(($"/api/{env.Version}/metrics/mailbox-provider-regions"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MailboxProviderRegionsMetricsResponse>>
        MailboxProviderRegionsMetrics(MetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MailboxProviderRegionsMetricsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(filter);
                return env.Client.Get<MailboxProviderRegionsMetricsResponse>(($"/api/{env.Version}/metrics/mailbox-provider-regions?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MailboxProvidersMetricsResponse>>
        MailboxProvidersMetrics()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MailboxProvidersMetricsResponse>>(
            (envIO, env) => env.Client.Get<MailboxProvidersMetricsResponse>(($"/api/{env.Version}/metrics/mailbox-providers"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MailboxProvidersMetricsResponse>>
        MailboxProvidersMetrics(MetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MailboxProvidersMetricsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(filter);
                return env.Client.Get<MailboxProvidersMetricsResponse>(($"/api/{env.Version}/metrics/mailbox-providers?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, CampaignsMetricsResponse>> CampaignsMetrics()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CampaignsMetricsResponse>>(
            (envIO, env) => env.Client.Get<CampaignsMetricsResponse>(($"/api/{env.Version}/metrics/campaigns"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, CampaignsMetricsResponse>> CampaignsMetrics(
        MetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CampaignsMetricsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(filter);
                return env.Client.Get<CampaignsMetricsResponse>(($"/api/{env.Version}/metrics/campaigns?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, TemplatesMetricsResponse>> TemplatesMetrics()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, TemplatesMetricsResponse>>(
            (envIO, env) => env.Client.Get<TemplatesMetricsResponse>(($"/api/{env.Version}/metrics/templates"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, TemplatesMetricsResponse>> TemplatesMetrics(
        MetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, TemplatesMetricsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(filter);
                return env.Client.Get<TemplatesMetricsResponse>(($"/api/{env.Version}/metrics/templates?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DomainsMetricsResponse>> DomainsMetrics()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DomainsMetricsResponse>>(
            (envIO, env) => env.Client.Get<DomainsMetricsResponse>(($"/api/{env.Version}/metrics/domains"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DomainsMetricsResponse>> DomainsMetrics(
        MetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DomainsMetricsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(filter);
                return env.Client.Get<DomainsMetricsResponse>(($"/api/{env.Version}/metrics/domains?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SubjectCampaignsMetricsResponse>>
        SubjectCampaignsMetrics()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SubjectCampaignsMetricsResponse>>(
            (envIO, env) => env.Client.Get<SubjectCampaignsMetricsResponse>(($"/api/{env.Version}/metrics/subject-campaigns"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SubjectCampaignsMetricsResponse>>
        SubjectCampaignsMetrics(MetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SubjectCampaignsMetricsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(filter);
                return env.Client.Get<SubjectCampaignsMetricsResponse>(($"/api/{env.Version}/metrics/subject-campaigns?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SendingDomainsMetricsResponse>>
        SendingDomainsMetrics()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SendingDomainsMetricsResponse>>(
            (envIO, env) => env.Client.Get<SendingDomainsMetricsResponse>(($"/api/{env.Version}/metrics/sending-domains"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SendingDomainsMetricsResponse>>
        SendingDomainsMetrics(MetricsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SendingDomainsMetricsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(filter);
                return env.Client.Get<SendingDomainsMetricsResponse>(($"/api/{env.Version}/metrics/sending-domains?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, InboxRateMetricsResponse>>
        InboxRateMetrics(DateTime from)
    {
        return InboxRateMetrics(from, new InboxRateFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, InboxRateMetricsResponse>> InboxRateMetrics(
        DateTime from, InboxRateFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, InboxRateMetricsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(from, filter);
                return env.Client.Get<InboxRateMetricsResponse>(($"/api/{env.Version}/metrics/benchmarks/inbox-rate?{queryString}"), envIO.Token);
            });
    }

    private static string ToQueryString(DateTime from, InboxRateFilter filter)
    {
        var collection = new NameValueCollection { { "from", from.ToString("s") } };

        if (filter.To != null) collection.Add("to", filter.To?.ToString("s"));
        collection.Add("industry_category", filter.IndustryCategory.ToString());

        collection.Add("mailbox_provider", filter.MailboxProvider.ToString());

        if (filter.Timezone != null) collection.Add("timezone", filter.Timezone);

        return NameValueCollectionExtensions.NameValueCollectionToQueryString(collection);
    }

    private static string ToQueryString(MetricsFilter filter)
    {
        var collection = new NameValueCollection();

        if (filter.Match != null) collection.Add("match", filter.Match);
        if (filter.Limit != null) collection.Add("limit", filter.Limit.ToString());
        if (filter.From != null) collection.Add("from", filter.From?.ToString("s"));
        if (filter.To != null) collection.Add("to", filter.To?.ToString("s"));
        if (filter.Timezone != null) collection.Add("timezone", filter.Timezone);

        return NameValueCollectionExtensions.NameValueCollectionToQueryString(collection);
    }

    // ReSharper disable once CognitiveComplexity
    private static string ToQueryString(DateTime from, IList<Metric> metrics, MetricsSummaryFilter filter)
    {
        var collection = new NameValueCollection
        {
            { "from", from.ToString("s") },
            { "metrics", string.Concat(',', metrics) }
        };

        if (filter.To != null) collection.Add("to", filter.To?.ToString("s"));
        if (filter.Delimiter != null) collection.Add("delimiter", filter.Delimiter);
        if (filter.QueryFilters != null) collection.Add("query_filters", filter.QueryFilters);
        if (filter.Domains != null) collection.Add("domains", string.Concat(',', filter.Domains));
        if (filter.Campaigns != null) collection.Add("campaigns", string.Concat(',', filter.Campaigns));
        if (filter.SubjectCampaigns != null)
            collection.Add("subject_campaigns", string.Concat(',', filter.SubjectCampaigns));
        if (filter.MailboxProviders != null)
            collection.Add("mailbox_providers", string.Concat(',', filter.MailboxProviders));
        if (filter.MailboxProviderRegions != null)
            collection.Add("mailbox_provider_regions", string.Concat(',', filter.MailboxProviderRegions));
        if (filter.Templates != null) collection.Add("templates", string.Concat(',', filter.Templates));
        if (filter.SendingIps != null) collection.Add("sending_ips", string.Concat(',', filter.SendingIps));
        if (filter.IpPools != null) collection.Add("ip_pools", string.Concat(',', filter.IpPools));
        if (filter.SendingDomains != null) collection.Add("sending_domains", string.Concat(',', filter.SendingDomains));
        if (filter.Subaccounts != null) collection.Add("subaccounts", string.Concat(',', filter.Subaccounts));
        if (filter.Domains != null) collection.Add("domains", string.Concat(',', filter.Domains));
        if (filter.Precision != null) collection.Add("precision", filter.Precision.ToString());
        collection.Add("timezone", filter.Timezone);

        return NameValueCollectionExtensions.NameValueCollectionToQueryString(collection);
    }

    private static string ToQueryString(DateTime from, DeliveriesByAttemptFilter filter)
    {
        var collection = new NameValueCollection
        {
            { "from", from.ToString("s") }
        };

        if (filter.To != null) collection.Add("to", filter.To?.ToString("s"));
        if (filter.Delimiter != null) collection.Add("delimiter", filter.Delimiter);
        if (filter.QueryFilters != null) collection.Add("query_filters", filter.QueryFilters);
        if (filter.Domains != null) collection.Add("domains", string.Concat(',', filter.Domains));
        if (filter.Campaigns != null) collection.Add("campaigns", string.Concat(',', filter.Campaigns));
        if (filter.MailboxProviders != null)
            collection.Add("mailbox_providers", string.Concat(',', filter.MailboxProviders));
        if (filter.MailboxProviderRegions != null)
            collection.Add("mailbox_provider_regions", string.Concat(',', filter.MailboxProviderRegions));
        if (filter.Templates != null) collection.Add("templates", string.Concat(',', filter.Templates));
        if (filter.SendingIps != null) collection.Add("sending_ips", string.Concat(',', filter.SendingIps));
        if (filter.IpPools != null) collection.Add("ip_pools", string.Concat(',', filter.IpPools));
        if (filter.SendingDomains != null) collection.Add("sending_domains", string.Concat(',', filter.SendingDomains));
        if (filter.Bindings != null) collection.Add("bindings", string.Concat(',', filter.Bindings));
        if (filter.BindingGroups != null) collection.Add("binding_groups", string.Concat(',', filter.BindingGroups));
        if (filter.Subaccounts != null) collection.Add("subaccounts", string.Concat(',', filter.Subaccounts));
        collection.Add("timezone", filter.Timezone);

        return NameValueCollectionExtensions.NameValueCollectionToQueryString(collection);
    }

    private static string ToQueryString(DateTime from, IList<Metric> metrics, AggregateMetricsFilter filter)
    {
        var collection = new NameValueCollection
        {
            { "from", from.ToString("s") },
            { "metrics", string.Concat(',', metrics) }
        };

        return ToQueryString(collection, filter);
    }

    // ReSharper disable once CognitiveComplexity
    private static string ToQueryString(NameValueCollection collection, AggregateMetricsFilter filter)
    {
        if (filter.To != null) collection.Add("to", filter.To?.ToString("s"));
        if (filter.Delimiter != null) collection.Add("delimiter", filter.Delimiter);
        if (filter.QueryFilters != null) collection.Add("query_filters", filter.QueryFilters);
        if (filter.Domains != null) collection.Add("domains", string.Concat(',', filter.Domains));
        if (filter.Campaigns != null) collection.Add("campaigns", string.Concat(',', filter.Campaigns));
        if (filter.SubjectCampaigns != null)
            collection.Add("subject_campaigns", string.Concat(',', filter.SubjectCampaigns));
        if (filter.MailboxProviders != null)
            collection.Add("mailbox_providers", string.Concat(',', filter.MailboxProviders));
        if (filter.MailboxProviderRegions != null)
            collection.Add("mailbox_provider_regions", string.Concat(',', filter.MailboxProviderRegions));
        if (filter.Templates != null) collection.Add("templates", string.Concat(',', filter.Templates));
        if (filter.SendingIps != null) collection.Add("sending_ips", string.Concat(',', filter.SendingIps));
        if (filter.IpPools != null) collection.Add("ip_pools", string.Concat(',', filter.IpPools));
        if (filter.SendingDomains != null) collection.Add("sending_domains", string.Concat(',', filter.SendingDomains));
        if (filter.Subaccounts != null) collection.Add("subaccounts", string.Concat(',', filter.Subaccounts));
        if (filter.Domains != null) collection.Add("domains", string.Concat(',', filter.Domains));
        if (filter.Precision != null) collection.Add("precision", filter.Precision.ToString());
        collection.Add("timezone", filter.Timezone);

        if (filter.Limit != null) collection.Add("limit", filter.Limit.ToString());
        if (filter.OrderBy != null) collection.Add("order_by", filter.OrderBy.ToString());

        return NameValueCollectionExtensions.NameValueCollectionToQueryString(collection);
    }

    private static string ToQueryString(DateTime from, IList<Metric> metrics, string sample,
        AggregateMetricsFilter filter)
    {
        var collection = new NameValueCollection
        {
            { "from", from.ToString("s") },
            { "metrics", string.Concat(',', metrics) },
            { "sample", sample }
        };

        return ToQueryString(collection, filter);
    }

    private static string ToQueryString(DateTime from, IList<Metric> metrics, EngagementDetailsFilter filter)
    {
        var collection = new NameValueCollection
        {
            { "from", from.ToString("s") },
            { "metrics", string.Concat(',', metrics) }
        };

        if (filter.To != null) collection.Add("to", filter.To?.ToString("s"));
        if (filter.Delimiter != null) collection.Add("delimiter", filter.Delimiter);
        if (filter.QueryFilters != null) collection.Add("query_filters", filter.QueryFilters);
        collection.Add("timezone", filter.Timezone);

        if (filter.Campaigns != null) collection.Add("campaigns", string.Concat(',', filter.Campaigns));
        if (filter.MailboxProviders != null)
            collection.Add("mailbox_providers", string.Concat(',', filter.MailboxProviders));
        if (filter.MailboxProviderRegions != null)
            collection.Add("mailbox_provider_regions", string.Concat(',', filter.MailboxProviderRegions));
        if (filter.Templates != null) collection.Add("templates", string.Concat(',', filter.Templates));
        if (filter.SendingDomains != null) collection.Add("sending_domains", string.Concat(',', filter.SendingDomains));
        if (filter.Subaccounts != null) collection.Add("subaccounts", string.Concat(',', filter.Subaccounts));
        if (filter.Limit != null) collection.Add("limit", filter.Limit.ToString());

        return NameValueCollectionExtensions.NameValueCollectionToQueryString(collection);
    }
}