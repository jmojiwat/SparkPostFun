using LanguageExt;
using static SparkPostFun.ClientExtensions;

namespace SparkPostFun.Accounts;

public static class AccountExtensions
{
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveAccountResponse>> RetrieveAccount()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveAccountResponse>>(
            env => env.Client.Get<RetrieveAccountResponse>($"/api/{env.Version}/account")
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveAccountResponse>> RetrieveAccount(string include)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveAccountResponse>>(
            env => env.Client.Get<RetrieveAccountResponse>($"/api/{env.Version}/account?include={include}")
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateAccountResponse>> UpdateAccount(int id, UpdateAccount request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateAccountResponse>>(
            env => env.Client.Put($"/api/{env.Version}/account/{id}", request)
                .MapAsync(ToResponse<UpdateAccountResponse>)
            );
    }
}