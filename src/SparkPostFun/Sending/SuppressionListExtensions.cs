using System.Collections.Specialized;
using LanguageExt;
using static SparkPostFun.ClientExtensions;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;

namespace SparkPostFun.Sending;

public static class SuppressionListExtensions
{
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, BulkCreateOrUpdateSuppressionsResponse>> BulkCreateOrUpdateSuppressions(BulkCreateOrUpdateSuppressions request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, BulkCreateOrUpdateSuppressionsResponse>>(
            (envIO, env) => env.Client.Put($"/api/{env.Version}/suppression-list", request, envIO.Token)
                .MapAsync(msg => ToResponse<BulkCreateOrUpdateSuppressionsResponse>(msg, envIO.Token))
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, CreateOrUpdateSuppressionResponse>> CreateOrUpdateSuppression(string recipient,
        CreateOrUpdateSuppression request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CreateOrUpdateSuppressionResponse>>(
            (envIO, env) => env.Client.Put(RecipientPath(env, recipient), request, envIO.Token)
                .MapAsync(msg => ToResponse<CreateOrUpdateSuppressionResponse>(msg, envIO.Token))
        );
    }

    /// <summary>
    /// Kept for compatibility. The recipient in the body is redundant; prefer the <see cref="CreateOrUpdateSuppression(string, CreateOrUpdateSuppression)"/> overload.
    /// </summary>
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, CreateOrUpdateSuppressionResponse>> CreateOrUpdateSuppression(string recipient,
        CreateOrUpdateSuppressionRecipient request) =>
        CreateOrUpdateSuppression(recipient, new CreateOrUpdateSuppression(request.Type) { Description = request.Description });

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteSuppression(string recipient)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) => env.Client.Delete(RecipientPath(env, recipient), envIO.Token)
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteSuppression(string recipient,
        DeleteSuppression request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) => env.Client.Delete(RecipientPath(env, recipient), request, envIO.Token)
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveSuppressionResponse>> RetrieveSuppression(string recipient) =>
        RetrieveSuppression(recipient, new RetrieveSuppressionFilter());

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveSuppressionResponse>> RetrieveSuppression(string recipient,
        RetrieveSuppressionFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveSuppressionResponse>>(
            (envIO, env) =>
            {
                var collection = ToQueryCollection(filter);
                return env.Client.Get<RetrieveSuppressionResponse>(WithQueryString(RecipientPath(env, recipient), collection), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveSuppressionResponse>> RetrieveSuppression(string recipient, int subaccountId) =>
        RetrieveSuppression(recipient, new RetrieveSuppressionFilter(), subaccountId);

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveSuppressionResponse>> RetrieveSuppression(string recipient,
        RetrieveSuppressionFilter filter, int subaccountId)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveSuppressionResponse>>(
            (envIO, env) =>
            {
                var collection = ToQueryCollection(filter);
                return env.Client.GetWithSubaccount<RetrieveSuppressionResponse>(WithQueryString(RecipientPath(env, recipient), collection), subaccountId, envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveSuppressionSummaryResponse>> RetrieveSuppressionSummary()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveSuppressionSummaryResponse>>(
            (envIO, env) => env.Client.Get<RetrieveSuppressionSummaryResponse>($"/api/{env.Version}/suppression-list/summary", envIO.Token)
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SearchSuppressionsResponse>> SearchSuppressions(SearchSuppressionsFilter filter)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SearchSuppressionsResponse>>(
            (envIO, env) =>
            {
                var collection = ToQueryCollection(filter);
                return env.Client.Get<SearchSuppressionsResponse>(WithQueryString($"/api/{env.Version}/suppression-list", collection), envIO.Token);
            });
    }

    private static string RecipientPath(SparkPostEnvironment env, string recipient) =>
        $"/api/{env.Version}/suppression-list/{EscapePath(recipient)}";

    internal static NameValueCollection ToQueryCollection(SearchSuppressionsFilter filter)
    {
        var collection = new NameValueCollection();

        AddIfNotNull("to", filter.To, collection);
        AddIfNotNull("from", filter.From, collection);
        AddIfNotNull("domain", filter.Domain, collection);
        AddIfNotEmpty("sources", filter.Sources, collection);
        AddIfNotEmpty("types", filter.Types, collection);
        AddIfNotNull("description", filter.Description, collection);
        AddIfNotNull("description_strict", filter.DescriptionStrict, collection);
        AddIfNotNull("cursor", filter.Cursor, collection);
        AddIfNotNull("per_page", filter.PerPage, collection);
        AddIfNotNull("page", filter.Page, collection);
        AddIfNotNull("sort", filter.Sort, collection);

        return collection;
    }

    internal static NameValueCollection ToQueryCollection(RetrieveSuppressionFilter filter)
    {
        var collection = new NameValueCollection();

        AddIfNotEmpty("types", filter.Types, collection);
        AddIfNotNull("cursor", filter.Cursor, collection);
        AddIfNotNull("per_page", filter.PerPage, collection);
        AddIfNotNull("page", filter.Page, collection);

        return collection;
    }
}
