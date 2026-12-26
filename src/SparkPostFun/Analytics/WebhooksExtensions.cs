using System;
using System.Collections.Specialized;
using LanguageExt;
using static SparkPostFun.ClientExtensions;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;
using static LanguageExt.Prelude;

namespace SparkPostFun.Analytics;

public static class WebhooksExtensions
{
    public static Eff<SparkPostEnvironment, Either<CreateWebhookErrorResponse, CreateWebhookResponse>>
        CreateWebhook(CreateWebhook request)
    {
        return Eff.lift<SparkPostEnvironment, Either<CreateWebhookErrorResponse, CreateWebhookResponse>>(
            (envIO, env) => env.Client.Post($"/api/{env.Version}/webhooks", request, envIO.Token)
                .MapAsync(msg => ToResponse<CreateWebhookErrorResponse, CreateWebhookResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveBatchStatusInformationResponse>>
        RetrieveBatchStatusInformation(Guid id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveBatchStatusInformationResponse>>(
            (envIO, env) => env.Client.Get<RetrieveBatchStatusInformationResponse>($"/api/{env.Version}/webhooks/{id}/batch-status", envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveBatchStatusInformationResponse>>
        RetrieveBatchStatusInformation(Guid id, int limit)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveBatchStatusInformationResponse>>(
            (envIO, env) =>
            {
                var collection = new NameValueCollection();
                AddIfNotNull("limit", limit, collection);
                return env.Client.Get<RetrieveBatchStatusInformationResponse>(WithQueryString($"/api/{env.Version}/webhooks/{id}/batch-status", collection), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateWebhookResponse>> UpdateWebhook(
        Guid id, UpdateWebhookRequest request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateWebhookResponse>>(
            (envIO, env) => env.Client.Put($"/api/{env.Version}/webhooks/{id}", request, envIO.Token)
                .MapAsync(msg => ToResponse<UpdateWebhookResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteWebhook(Guid id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) => env.Client.Delete($"/api/{env.Version}/webhooks/{id}", envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListWebhooksResponse>> ListWebhooks()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListWebhooksResponse>>(
            (envIO, env) => env.Client.Get<ListWebhooksResponse>($"/api/{env.Version}/webhooks", envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListWebhooksResponse>> ListWebhooks(
        string timezone)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListWebhooksResponse>>(
            (envIO, env) =>
            {
                var collection = new NameValueCollection();
                AddIfNotNull("timezone", timezone, collection);
                return env.Client.Get<ListWebhooksResponse>(WithQueryString($"/api/{env.Version}/webhooks", collection), envIO.Token);
            });
    }
}