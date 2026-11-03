using System;
using System.Threading.Tasks;
using LanguageExt;
using static SparkPostFun.ClientExtensions;
using static LanguageExt.Prelude;

namespace SparkPostFun.Analytics;

public static class WebhooksExtensions
{
    public static Eff<SparkPostEnvironment, Either<CreateWebhookErrorResponse, CreateWebhookResponse>>
        CreateWebhook(CreateWebhook request)
    {
        return Eff.lift<SparkPostEnvironment, Either<CreateWebhookErrorResponse, CreateWebhookResponse>>(
            env => env.Client.Post(($"/api/{env.Version}/webhooks"), request)
                .MapAsync(ToResponse<CreateWebhookErrorResponse, CreateWebhookResponse>)
            );
    }

    /*
    public static Reader<SparkPostEnvironment, Task<Either<ErrorResponse, ValidateWebhookResponse>>> ValidateWebhook(Guid id, ValidateWebhookRequest request)
    {
        throw new NotImplementedException();

            let requestUrl = $"/api/{env.Version}/webhooks/{id}/validate";
select env.Client.Post(requestUrl, request)
            .MapAsync(ToResponse<ValidateWebhookResponse>);
    }

    public static Reader<SparkPostEnvironment, Task<Either<ErrorResponse, RetrieveWebhookResponse>>> RetrieveWebhook(Guid id)
    {
        throw new NotImplementedException();
            let requestUrl = $"/api/{env.Version}/webhooks/{id}";
select env.Client.Get<RetrieveWebhookResponse>(requestUrl);
    }
    */

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveBatchStatusInformationResponse>>
        RetrieveBatchStatusInformation(Guid id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveBatchStatusInformationResponse>>(
            env => env.Client.Get<RetrieveBatchStatusInformationResponse>(($"/api/{env.Version}/webhooks/{id}/batch-status"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveBatchStatusInformationResponse>>
        RetrieveBatchStatusInformation(Guid id, int limit)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveBatchStatusInformationResponse>>(
            env => env.Client.Get<RetrieveBatchStatusInformationResponse>(($"/api/{env.Version}/webhooks/{id}/batch-status?limit={limit}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateWebhookResponse>> UpdateWebhook(
        Guid id, UpdateWebhookRequest request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateWebhookResponse>>(
            env => env.Client.Put(($"/api/{env.Version}/webhooks/{id}"), request)
                .MapAsync(ToResponse<UpdateWebhookResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteWebhook(Guid id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            env => env.Client.Delete(($"/api/{env.Version}/webhooks/{id}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListWebhooksResponse>> ListWebhooks()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListWebhooksResponse>>(
            env => env.Client.Get<ListWebhooksResponse>(($"/api/{env.Version}/webhooks"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListWebhooksResponse>> ListWebhooks(
        string timezone)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListWebhooksResponse>>(
            env => env.Client.Get<ListWebhooksResponse>(($"/api/{env.Version}/webhooks?timezone={timezone}"))
            );
    }
}