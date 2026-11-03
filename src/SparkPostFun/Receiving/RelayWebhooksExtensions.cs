using System;
using System.Threading.Tasks;
using LanguageExt;
using static SparkPostFun.ClientExtensions;
using static LanguageExt.Prelude;

namespace SparkPostFun.Receiving;

public static class RelayWebhooksExtensions
{
    public static Eff<SparkPostEnvironment, Either<CreateRelayWebhookErrorResponse, CreateRelayWebhookResponse>>
        CreateRelayWebhook(CreateRelayWebhook request)
    {
        return Eff.lift<SparkPostEnvironment, Either<CreateRelayWebhookErrorResponse, CreateRelayWebhookResponse>>(
            env => env.Client.Post(($"/api/{env.Version}/relay-webhooks"), request)
                .MapAsync(ToResponse<CreateRelayWebhookErrorResponse, CreateRelayWebhookResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ValidateRelayWebhookResponse>>
        ValidateRelayWebhook(Guid id, ValidateRelayWebhook request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ValidateRelayWebhookResponse>>(
            env => env.Client.Post(($"/api/{env.Version}/relay-webhooks/{id}/validate"), request)
                .MapAsync(ToResponse<ValidateRelayWebhookResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveRelayWebhookResponse>>
        RetrieveRelayWebhook(Guid id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveRelayWebhookResponse>>(
            env => env.Client.Get<RetrieveRelayWebhookResponse>(($"/api/{env.Version}/relay-webhooks/{id}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateWebhookResponse>> UpdateRelayWebhook(
        Guid id, UpdateRelayWebhookRequest request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateWebhookResponse>>(
            env => env.Client.Put(($"/api/{env.Version}/relay-webhooks/{id}"), request)
                .MapAsync(ToResponse<UpdateWebhookResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteRelayWebhook(string id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            env => env.Client.Delete(($"/api/{env.Version}/relay-webhooks/{id}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListRelayWebhooksResponse>>
        ListRelayWebhooks(this Client @this)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListRelayWebhooksResponse>>(
            env => env.Client.Get<ListRelayWebhooksResponse>(($"/api/{env.Version}/relay-webhooks"))
            );
    }
}