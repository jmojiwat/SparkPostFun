using LanguageExt;
using static SparkPostFun.ClientExtensions;

namespace SparkPostFun.Accounts;

public static class DataPrivacyExtensions
{
    public static Eff<SparkPostEnvironment, Either<DataPrivacyErrorResponse, AddDataPrivacyResponse>>
        AddRequestToBeForgotten(AddDataPrivacy request)
    {
        return Eff.lift<SparkPostEnvironment, Either<DataPrivacyErrorResponse, AddDataPrivacyResponse>>(
            (envIO, env) => env.Client.Post($"/api/{env.Version}/data-privacy/rtbf-request", request, envIO.Token)
                .MapAsync(msg => ToResponse<DataPrivacyErrorResponse, AddDataPrivacyResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<DataPrivacyErrorResponse, AddDataPrivacyResponse>>
        AddOptOut(AddDataPrivacy request)
    {
        return Eff.lift<SparkPostEnvironment, Either<DataPrivacyErrorResponse, AddDataPrivacyResponse>>(
            (envIO, env) => env.Client.Post($"/api/{env.Version}/data-privacy/opt-out-request", request, envIO.Token)
                .MapAsync(msg => ToResponse<DataPrivacyErrorResponse, AddDataPrivacyResponse>(msg, envIO.Token))
            );
    }
}