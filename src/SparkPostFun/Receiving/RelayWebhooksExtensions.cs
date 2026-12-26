using System;
using System.Threading.Tasks;
using LanguageExt;
using static SparkPostFun.ClientExtensions;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;
using static LanguageExt.Prelude;

namespace SparkPostFun.Receiving;

public static class RelayWebhooksExtensions
{
    public static Eff<SparkPostEnvironment, Either<CreateRelayWebhookErrorResponse, CreateRelayWebhookResponse>>
        CreateRelayWebhook(CreateRelayWebhook request)
    {
        return Eff.lift<SparkPostEnvironment, Either<CreateRelayWebhookErrorResponse, CreateRelayWebhookResponse>>(
            (envIO, env) => env.Client.Post(($"/api/{env.Version}/relay-webhooks"), request, envIO.Token)
                .MapAsync(msg => ToResponse<CreateRelayWebhookErrorResponse, CreateRelayWebhookResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ValidateRelayWebhookResponse>>
        ValidateRelayWebhook(Guid id, ValidateRelayWebhook request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ValidateRelayWebhookResponse>>(
            (envIO, env) => env.Client.Post(($"/api/{env.Version}/relay-webhooks/{id}/validate"), request, envIO.Token)
                .MapAsync(msg => ToResponse<ValidateRelayWebhookResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveRelayWebhookResponse>>
        RetrieveRelayWebhook(Guid id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveRelayWebhookResponse>>(
            (envIO, env) => env.Client.Get<RetrieveRelayWebhookResponse>(($"/api/{env.Version}/relay-webhooks/{id}"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateWebhookResponse>> UpdateRelayWebhook(
        Guid id, UpdateRelayWebhookRequest request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateWebhookResponse>>(
            (envIO, env) => env.Client.Put(($"/api/{env.Version}/relay-webhooks/{id}"), request, envIO.Token)
                .MapAsync(msg => ToResponse<UpdateWebhookResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteRelayWebhook(string id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) => env.Client.Delete(($"/api/{env.Version}/relay-webhooks/{EscapePath(id)}"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListRelayWebhooksResponse>>
        ListRelayWebhooks(this Client @this)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListRelayWebhooksResponse>>(
            (envIO, env) => env.Client.Get<ListRelayWebhooksResponse>(($"/api/{env.Version}/relay-webhooks"), envIO.Token)
            );
    }
}