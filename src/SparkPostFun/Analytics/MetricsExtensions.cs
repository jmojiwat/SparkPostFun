using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Threading.Tasks;
using LanguageExt;
using SparkPostFun.Infrastructure;
using static LanguageExt.Prelude;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;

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

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsSummaryResponse>> MetricsSummary(DateTime from, IList<Metric> metrics)
    {
        return MetricsSummary(from, metrics, new MetricsSummaryFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, MetricsSummaryResponse>> MetricsSummary(DateTime from, IList<Metric> metrics, MetricsSummaryFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, MetricsSummaryResponse>>(
            (envIO, env) =>
            {
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<MetricsSummaryResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<MetricsByRecipientDomainResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/domain", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<MetricsBySendingIpResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/sending-ip", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<MetricsByIpPoolResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/ip-pool", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<MetricsBySendingDomainResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/sending-domain", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<MetricsBySubaccountResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/subaccount", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, sample, filter);
                return env.Client.Get<MetricsByCampaignResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/campaign", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<MetricsByTemplateResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/template", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<MetricsBySubjectCampaignResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/subject-campaign", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<MetricsByWatchedDomainResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/watched-domain", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<MetricsByMailboxProviderResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/mailbox-provider", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<MetricsByMailboxProviderRegionResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/mailbox-provider-region", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<TimeSeriesMetricsResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/time-series", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<BounceReasonMetricsResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/bounce-reason", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<BounceReasonMetricsByDomainResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/bounce-reason/domain", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<BounceClassificationMetricsResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/bounce-classification", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<RejectionReasonMetricsResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/rejection-reason", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<RejectionReasonMetricsByDomainResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/rejection-reason/domain", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<DelayReasonMetricsResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/delay-reason", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<DelayReasonMetricsByDomainResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/delay-reason/domain", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, metrics, filter);
                return env.Client.Get<EngagementDetailsResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/link-name", collection), envIO.Token);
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
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DeliveriesByAttemptResponse>>(
            (envIO, env) =>
            {
                var collection = ToQueryCollection(from, filter);
                return env.Client.Get<DeliveriesByAttemptResponse>(WithQueryString($"/api/{env.Version}/metrics/deliverability/attempt", collection), envIO.Token);
            });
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
                var collection = ToQueryCollection(filter);
                return env.Client.Get<IpPoolsMetricsResponse>(WithQueryString($"/api/{env.Version}/metrics/ip-pools", collection), envIO.Token);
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
                var collection = ToQueryCollection(filter);
                return env.Client.Get<SendingIpsMetricsResponse>(WithQueryString($"/api/{env.Version}/metrics/sending-ips", collection), envIO.Token);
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
                var collection = ToQueryCollection(filter);
                return env.Client.Get<MailboxProviderRegionsMetricsResponse>(WithQueryString($"/api/{env.Version}/metrics/mailbox-provider-regions", collection), envIO.Token);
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
                var collection = ToQueryCollection(filter);
                return env.Client.Get<MailboxProvidersMetricsResponse>(WithQueryString($"/api/{env.Version}/metrics/mailbox-providers", collection), envIO.Token);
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
                var collection = ToQueryCollection(filter);
                return env.Client.Get<CampaignsMetricsResponse>(WithQueryString($"/api/{env.Version}/metrics/campaigns", collection), envIO.Token);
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
                var collection = ToQueryCollection(filter);
                return env.Client.Get<TemplatesMetricsResponse>(WithQueryString($"/api/{env.Version}/metrics/templates", collection), envIO.Token);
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
                var collection = ToQueryCollection(filter);
                return env.Client.Get<DomainsMetricsResponse>(WithQueryString($"/api/{env.Version}/metrics/domains", collection), envIO.Token);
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
                var collection = ToQueryCollection(filter);
                return env.Client.Get<SubjectCampaignsMetricsResponse>(WithQueryString($"/api/{env.Version}/metrics/subject-campaigns", collection), envIO.Token);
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
                var collection = ToQueryCollection(filter);
                return env.Client.Get<SendingDomainsMetricsResponse>(WithQueryString($"/api/{env.Version}/metrics/sending-domains", collection), envIO.Token);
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
                var collection = ToQueryCollection(from, filter);
                return env.Client.Get<InboxRateMetricsResponse>(WithQueryString($"/api/{env.Version}/metrics/benchmarks/inbox-rate", collection), envIO.Token);
            });
    }

    private static NameValueCollection ToQueryCollection(DateTime from, InboxRateFilter filter)
    {
        var collection = new NameValueCollection();

        AddIfNotNull("from", from, collection);
        AddIfNotNull("to", filter.To, collection);
        AddIfNotNull("industry_category", (IndustryCategory?)filter.IndustryCategory, collection);
        AddIfNotNull("mailbox_provider", (MailboxProvider?)filter.MailboxProvider, collection);
        AddIfNotNull("timezone", filter.Timezone, collection);

        return collection;
    }

    private static NameValueCollection ToQueryCollection(MetricsFilter filter)
    {
        var collection = new NameValueCollection();

        AddIfNotNull("match", filter.Match, collection);
        AddIfNotNull("limit", filter.Limit, collection);
        AddIfNotNull("from", filter.From, collection);
        AddIfNotNull("to", filter.To, collection);
        AddIfNotNull("timezone", filter.Timezone, collection);

        return collection;
    }

    private static NameValueCollection ToQueryCollection(DateTime from, IList<Metric> metrics, MetricsSummaryFilter filter)
    {
        var collection = new NameValueCollection();

        AddIfNotNull("from", from, collection);
        AddIfNotEmpty("metrics", metrics, collection);
        AddIfNotNull("to", filter.To, collection);
        AddIfNotNull("delimiter", filter.Delimiter, collection);
        AddIfNotNull("query_filters", filter.QueryFilters, collection);
        AddIfNotEmpty("domains", filter.Domains, collection);
        AddIfNotEmpty("campaigns", filter.Campaigns, collection);
        AddIfNotEmpty("subject_campaigns", filter.SubjectCampaigns, collection);
        AddIfNotEmpty("mailbox_providers", filter.MailboxProviders, collection);
        AddIfNotEmpty("mailbox_provider_regions", filter.MailboxProviderRegions, collection);
        AddIfNotEmpty("templates", filter.Templates, collection);
        AddIfNotEmpty("sending_ips", filter.SendingIps, collection);
        AddIfNotEmpty("ip_pools", filter.IpPools, collection);
        AddIfNotEmpty("sending_domains", filter.SendingDomains, collection);
        AddIfNotEmpty("subaccounts", filter.Subaccounts, collection);
        AddIfNotNull("precision", filter.Precision?.ToString(), collection);
        AddIfNotNull("timezone", filter.Timezone, collection);

        return collection;
    }

    private static NameValueCollection ToQueryCollection(DateTime from, DeliveriesByAttemptFilter filter)
    {
        var collection = new NameValueCollection();

        AddIfNotNull("from", from, collection);
        AddIfNotNull("to", filter.To, collection);
        AddIfNotNull("delimiter", filter.Delimiter, collection);
        AddIfNotNull("query_filters", filter.QueryFilters, collection);
        AddIfNotEmpty("domains", filter.Domains, collection);
        AddIfNotEmpty("campaigns", filter.Campaigns, collection);
        AddIfNotEmpty("mailbox_providers", filter.MailboxProviders, collection);
        AddIfNotEmpty("mailbox_provider_regions", filter.MailboxProviderRegions, collection);
        AddIfNotEmpty("templates", filter.Templates, collection);
        AddIfNotEmpty("sending_ips", filter.SendingIps, collection);
        AddIfNotEmpty("ip_pools", filter.IpPools, collection);
        AddIfNotEmpty("sending_domains", filter.SendingDomains, collection);
        AddIfNotEmpty("bindings", filter.Bindings, collection);
        AddIfNotEmpty("binding_groups", filter.BindingGroups, collection);
        AddIfNotEmpty("subaccounts", filter.Subaccounts, collection);
        AddIfNotNull("timezone", filter.Timezone, collection);

        return collection;
    }

    private static NameValueCollection ToQueryCollection(DateTime from, IList<Metric> metrics, AggregateMetricsFilter filter)
    {
        var collection = new NameValueCollection();

        AddIfNotNull("from", from, collection);
        AddIfNotEmpty("metrics", metrics, collection);

        return AddAggregateMetricsFilters(collection, filter);
    }

    private static NameValueCollection AddAggregateMetricsFilters(NameValueCollection collection, AggregateMetricsFilter filter)
    {
        AddIfNotNull("to", filter.To, collection);
        AddIfNotNull("delimiter", filter.Delimiter, collection);
        AddIfNotNull("query_filters", filter.QueryFilters, collection);
        AddIfNotEmpty("domains", filter.Domains, collection);
        AddIfNotEmpty("campaigns", filter.Campaigns, collection);
        AddIfNotEmpty("subject_campaigns", filter.SubjectCampaigns, collection);
        AddIfNotEmpty("mailbox_providers", filter.MailboxProviders, collection);
        AddIfNotEmpty("mailbox_provider_regions", filter.MailboxProviderRegions, collection);
        AddIfNotEmpty("templates", filter.Templates, collection);
        AddIfNotEmpty("sending_ips", filter.SendingIps, collection);
        AddIfNotEmpty("ip_pools", filter.IpPools, collection);
        AddIfNotEmpty("sending_domains", filter.SendingDomains, collection);
        AddIfNotEmpty("subaccounts", filter.Subaccounts, collection);
        AddIfNotNull("precision", filter.Precision?.ToString(), collection);
        AddIfNotNull("timezone", filter.Timezone, collection);
        AddIfNotNull("limit", filter.Limit, collection);
        AddIfNotNull("order_by", filter.OrderBy, collection);

        return collection;
    }

    private static NameValueCollection ToQueryCollection(DateTime from, IList<Metric> metrics, string sample,
        AggregateMetricsFilter filter)
    {
        var collection = new NameValueCollection();

        AddIfNotNull("from", from, collection);
        AddIfNotEmpty("metrics", metrics, collection);
        AddIfNotNull("sample", sample, collection);

        return AddAggregateMetricsFilters(collection, filter);
    }

    private static NameValueCollection ToQueryCollection(DateTime from, IList<Metric> metrics, EngagementDetailsFilter filter)
    {
        var collection = new NameValueCollection();

        AddIfNotNull("from", from, collection);
        AddIfNotEmpty("metrics", metrics, collection);
        AddIfNotNull("to", filter.To, collection);
        AddIfNotNull("delimiter", filter.Delimiter, collection);
        AddIfNotNull("query_filters", filter.QueryFilters, collection);
        AddIfNotNull("timezone", filter.Timezone, collection);
        AddIfNotEmpty("campaigns", filter.Campaigns, collection);
        AddIfNotEmpty("mailbox_providers", filter.MailboxProviders, collection);
        AddIfNotEmpty("mailbox_provider_regions", filter.MailboxProviderRegions, collection);
        AddIfNotEmpty("templates", filter.Templates, collection);
        AddIfNotEmpty("sending_domains", filter.SendingDomains, collection);
        AddIfNotEmpty("subaccounts", filter.Subaccounts, collection);
        AddIfNotNull("limit", filter.Limit, collection);

        return collection;
    }
}