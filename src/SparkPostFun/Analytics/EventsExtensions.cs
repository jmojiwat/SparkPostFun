using System.Collections.Specialized;
using System.Threading.Tasks;
using LanguageExt;
using SparkPostFun.Infrastructure;
using static LanguageExt.Prelude;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;

namespace SparkPostFun.Analytics;

public static class EventsExtensions
{
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, EventsDocumentationResponse>> EventsDocumentation()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, EventsDocumentationResponse>>(
            (envIO, env) => env.Client.Get<EventsDocumentationResponse>(($"/api/{env.Version}/events/message/documentation"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, EventsSamplesResponse>> EventsSamples()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, EventsSamplesResponse>>(
            (envIO, env) => env.Client.Get<EventsSamplesResponse>(($"/api/{env.Version}/events/message/samples"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, EventsSamplesResponse>> EventsSamples(string events)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, EventsSamplesResponse>>(
            (envIO, env) =>
            {
                var collection = new NameValueCollection();
                AddIfNotNull("events", events, collection);
                return env.Client.Get<EventsSamplesResponse>(WithQueryString($"/api/{env.Version}/events/message/samples", collection), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrievePageEventsResponse>> RetrievePage()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrievePageEventsResponse>>(
            (envIO, env) => env.Client.Get<RetrievePageEventsResponse>(($"/api/{env.Version}/events/message"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrievePageEventsResponse>> RetrievePage(PageFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrievePageEventsResponse>>(
            (envIO, env) =>
            {
                var collection = ToQueryCollection(filter);
                return env.Client.Get<RetrievePageEventsResponse>(WithQueryString($"/api/{env.Version}/events/message", collection), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrievePageEventsResponse>> RetrieveFirstPage(FirstPageFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrievePageEventsResponse>>(
            (envIO, env) =>
            {
                var collection = ToQueryCollection(filter);
                return env.Client.Get<RetrievePageEventsResponse>(WithQueryString($"/api/{env.Version}/events/message", collection), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SearchIngestEventsResponse>> SearchIngestEvents()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SearchIngestEventsResponse>>(
            (envIO, env) => env.Client.Get<SearchIngestEventsResponse>(($"/api/{env.Version}/events/ingest"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SearchIngestEventsResponse>> SearchIngestEvents(SearchIngestEventsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SearchIngestEventsResponse>>(
            (envIO, env) =>
            {
                var collection = ToQueryCollection(filter);
                return env.Client.Get<SearchIngestEventsResponse>(WithQueryString($"/api/{env.Version}/events/ingest", collection), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SearchMessageEventsResponse>> SearchMessageEvents()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SearchMessageEventsResponse>>(
            (envIO, env) => env.Client.Get<SearchMessageEventsResponse>(($"/api/{env.Version}/events/message"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SearchMessageEventsResponse>> SearchMessageEvents(SearchMessageEventsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SearchMessageEventsResponse>>(
            (envIO, env) =>
            {
                var collection = ToQueryCollection(filter);
                return env.Client.Get<SearchMessageEventsResponse>(WithQueryString($"/api/{env.Version}/events/message", collection), envIO.Token);
            });
    }


    private static NameValueCollection ToQueryCollection(SearchMessageEventsFilter filter)
    {
        var collection = new NameValueCollection();

        AddIfNotNull("from", filter.From, collection);
        AddIfNotNull("to", filter.To, collection);
        AddIfNotNull("cursor", filter.Cursor, collection);
        AddIfNotNull("per_page", filter.PerPage, collection);
        AddIfNotNull("delimiter", filter.Delimiter, collection);
        AddIfNotEmpty("event_ids", filter.EventIds, collection);
        AddIfNotEmpty("events", filter.Events, collection);
        AddIfNotEmpty("recipients", filter.Recipients, collection);
        AddIfNotEmpty("recipient_domains", filter.RecipientDomains, collection);
        AddIfNotEmpty("from_addresses", filter.FromAddresses, collection);
        AddIfNotEmpty("sending_domains", filter.SendingDomains, collection);
        AddIfNotEmpty("subjects", filter.Subjects, collection);
        AddIfNotEmpty("bounce_classes", filter.BounceClasses, collection);
        AddIfNotEmpty("reasons", filter.Reasons, collection);
        AddIfNotEmpty("campaigns", filter.Campaigns, collection);
        AddIfNotEmpty("templates", filter.Templates, collection);
        AddIfNotEmpty("sending_ips", filter.SendingIps, collection);
        AddIfNotEmpty("ip_pools", filter.IpPools, collection);
        AddIfNotEmpty("subaccounts", filter.Subaccounts, collection);
        AddIfNotEmpty("messages", filter.Messages, collection);
        AddIfNotEmpty("transmissions", filter.Transmissions, collection);
        AddIfNotEmpty("mailbox_providers", filter.MailboxProviders, collection);
        AddIfNotEmpty("mailbox_provider_regions", filter.MailboxProviderRegions, collection);
        AddIfNotEmpty("ab_tests", filter.AbTests, collection);
        AddIfNotEmpty("ab_test_versions", filter.AbTestVersions, collection);

        return collection;
    }

    private static NameValueCollection ToQueryCollection(SearchIngestEventsFilter filter)
    {
        var collection = new NameValueCollection();

        AddIfNotNull("from", filter.From, collection);
        AddIfNotNull("to", filter.To, collection);
        AddIfNotNull("cursor", filter.Cursor, collection);
        AddIfNotNull("per_page", filter.PerPage, collection);
        AddIfNotNull("delimiter", filter.Delimiter, collection);
        AddIfNotEmpty("events", filter.Events, collection);
        AddIfNotEmpty("event_ids", filter.EventIds, collection);
        AddIfNotEmpty("batch_ids", filter.BatchIds, collection);
        AddIfNotNull("retryable", filter.Retryable, collection);
        AddIfNotEmpty("subaccounts", filter.Subaccounts, collection);

        return collection;
    }

    private static NameValueCollection ToQueryCollection(PageFilter filter)
    {
        var collection = new NameValueCollection();

        AddIfNotNull("per_page", filter.PerPage, collection);
        AddIfNotNull("cursor", filter.Cursor, collection);

        return collection;
    }

    private static NameValueCollection ToQueryCollection(FirstPageFilter filter)
    {
        var collection = new NameValueCollection();

        AddIfNotNull("per_page", filter.PerPage, collection);
        AddIfNotNull("cursor", filter.Cursor, collection);

        return collection;
    }
}