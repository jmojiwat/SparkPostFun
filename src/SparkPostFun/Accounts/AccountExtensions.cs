using System.Collections.Specialized;
using LanguageExt;
using static SparkPostFun.ClientExtensions;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;

namespace SparkPostFun.Accounts;

public static class AccountExtensions
{
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveAccountResponse>> RetrieveAccount()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveAccountResponse>>(
            (envIO, env) => env.Client.Get<RetrieveAccountResponse>($"/api/{env.Version}/account", envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveAccountResponse>> RetrieveAccount(string include)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveAccountResponse>>(
            (envIO, env) =>
            {
                var collection = new NameValueCollection();
                AddIfNotNull("include", include, collection);
                return env.Client.Get<RetrieveAccountResponse>(WithQueryString($"/api/{env.Version}/account", collection), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateAccountResponse>> UpdateAccount(int id, UpdateAccount request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateAccountResponse>>(
            (envIO, env) => env.Client.Put($"/api/{env.Version}/account/{id}", request, envIO.Token)
                .MapAsync(msg => ToResponse<UpdateAccountResponse>(msg, envIO.Token))
            );
    }
}