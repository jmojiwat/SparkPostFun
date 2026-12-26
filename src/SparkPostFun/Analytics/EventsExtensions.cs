using System.Collections.Specialized;
using System.Threading.Tasks;
using LanguageExt;
using SparkPostFun.Infrastructure;
using static LanguageExt.Prelude;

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
            (envIO, env) => env.Client.Get<EventsSamplesResponse>(($"/api/{env.Version}/events/message/samples?events={events}"), envIO.Token)
            );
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
                var queryString = ToQueryString(filter);
                return env.Client.Get<RetrievePageEventsResponse>(($"/api/{env.Version}/events/message?{queryString}"), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrievePageEventsResponse>> RetrieveFirstPage(FirstPageFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrievePageEventsResponse>>(
            (envIO, env) =>
            {
                var queryString = ToQueryString(filter);
                return env.Client.Get<RetrievePageEventsResponse>(($"/api/{env.Version}/events/message?{queryString}"), envIO.Token);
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
                var queryString = ToQueryString(filter);
                return env.Client.Get<SearchIngestEventsResponse>(($"/api/{env.Version}/events/ingest?{queryString}"), envIO.Token);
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
                var queryString = ToQueryString(filter);
                return env.Client.Get<SearchMessageEventsResponse>(($"/api/{env.Version}/events/message?{queryString}"), envIO.Token);
            });
    }


    // ReSharper disable once CognitiveComplexity
    private static string ToQueryString(SearchMessageEventsFilter filter)
    {
        var collection = new NameValueCollection();

        if (filter.From != null)
        {
            collection.Add("from", filter.From.ToString());
        }

        if (filter.To != null)
        {
            collection.Add("to", filter.To.ToString());
        }

        if (filter.Cursor != null)
        {
            collection.Add("cursor", filter.Cursor);
        }

        if (filter.PerPage != null)
        {
            collection.Add("per_page", filter.PerPage.ToString());
        }

        if (filter.Delimiter != null)
        {
            collection.Add("delimiter", filter.Delimiter);
        }

        if (filter.EventIds != null)
        {
            collection.Add("event_ids", string.Concat(',', filter.EventIds));
        }

        if (filter.Events != null)
        {
            collection.Add("events", string.Concat(',', filter.Events));
        }

        if (filter.Recipients != null)
        {
            collection.Add("recipients", string.Concat(',', filter.Recipients));
        }

        if (filter.RecipientDomains != null)
        {
            collection.Add("recipient_domains", string.Concat(',', filter.RecipientDomains));
        }

        if (filter.FromAddresses != null)
        {
            collection.Add("from_addresses", string.Concat(',', filter.FromAddresses));
        }

        if (filter.SendingDomains != null)
        {
            collection.Add("sending_domains", string.Concat(',', filter.SendingDomains));
        }

        if (filter.Subjects != null)
        {
            collection.Add("subjects", string.Concat(',', filter.Subjects));
        }

        if (filter.BounceClasses != null)
        {
            collection.Add("bounce_classes", string.Concat(',', filter.BounceClasses));
        }

        if (filter.Reasons != null)
        {
            collection.Add("reasons", string.Concat(',', filter.Reasons));
        }

        if (filter.Campaigns != null)
        {
            collection.Add("campaigns", string.Concat(',', filter.Campaigns));
        }

        if (filter.Templates != null)
        {
            collection.Add("templates", string.Concat(',', filter.Templates));
        }

        if (filter.SendingIps != null)
        {
            collection.Add("sending_ips", string.Concat(',', filter.SendingIps));
        }

        if (filter.IpPools != null)
        {
            collection.Add("ip_pools", string.Concat(',', filter.IpPools));
        }

        if (filter.Subaccounts != null)
        {
            collection.Add("subaccounts", string.Concat(',', filter.Subaccounts));
        }

        if (filter.Messages != null)
        {
            collection.Add("messages", string.Concat(',', filter.Messages));
        }

        if (filter.Transmissions != null)
        {
            collection.Add("transmissions", string.Concat(',', filter.Transmissions));
        }

        if (filter.MailboxProviders != null)
        {
            collection.Add("mailbox_providers", string.Concat(',', filter.MailboxProviders));
        }

        if (filter.MailboxProviderRegions != null)
        {
            collection.Add("mailbox_provider_regions", string.Concat(',', filter.MailboxProviderRegions));
        }

        if (filter.AbTests != null)
        {
            collection.Add("ab_tests", string.Concat(',', filter.AbTests));
        }

        if (filter.AbTestVersions != null)
        {
            collection.Add("ab_test_versions", string.Concat(',', filter.AbTestVersions));
        }

        return NameValueCollectionExtensions.NameValueCollectionToQueryString(collection);
    }

    private static string ToQueryString(SearchIngestEventsFilter filter)
    {
        var collection = new NameValueCollection();

        if (filter.From != null)
        {
            collection.Add("from", filter.From?.ToString("s"));
        }

        if (filter.To != null)
        {
            collection.Add("to", filter.To?.ToString("s"));
        }

        if (filter.Cursor != null)
        {
            collection.Add("cursor", filter.Cursor);
        }

        if (filter.PerPage != null)
        {
            collection.Add("per_page", filter.PerPage.ToString());
        }

        if (filter.Delimiter != null)
        {
            collection.Add("delimiter", filter.Delimiter);
        }

        if (filter.Events != null)
        {
            collection.Add("events", string.Concat(',', filter.Events));
        }

        if (filter.EventIds != null)
        {
            collection.Add("event_ids", string.Concat(',', filter.Events));
        }

        if (filter.BatchIds != null)
        {
            collection.Add("batch_ids", string.Concat(',', filter.Events));
        }

        if (filter.Retryable != null)
        {
            collection.Add("retryable", filter.Retryable.ToString());
        }

        if (filter.Subaccounts != null)
        {
            collection.Add("subaccounts", string.Concat(',', filter.Subaccounts));
        }

        return NameValueCollectionExtensions.NameValueCollectionToQueryString(collection);
    }

    private static string ToQueryString(PageFilter filter)
    {
        var collection = new NameValueCollection();

        if (filter.PerPage != null)
        {
            collection.Add("per_page", filter.PerPage.ToString());
        }

        if (filter.Cursor != null)
        {
            collection.Add("cursor", filter.Cursor);
        }

        return NameValueCollectionExtensions.NameValueCollectionToQueryString(collection);
    }

    private static string ToQueryString(FirstPageFilter filter)
    {
        var collection = new NameValueCollection();

        if (filter.PerPage != null)
        {
            collection.Add("per_page", filter.PerPage.ToString());
        }

        if (filter.Cursor != null)
        {
            collection.Add("cursor", filter.Cursor);
        }

        return NameValueCollectionExtensions.NameValueCollectionToQueryString(collection);
    }
}