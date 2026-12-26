using System.Threading.Tasks;
using LanguageExt;
using static SparkPostFun.ClientExtensions;
using static LanguageExt.Prelude;

namespace SparkPostFun.Accounts;

public static class SubaccountExtensions
{
    public static Eff<SparkPostEnvironment, Either<SubaccountErrorResponse, CreateSubaccountResponse>>
        CreateSubaccount(CreateSubaccount request)
    {
        return Eff.lift<SparkPostEnvironment, Either<SubaccountErrorResponse, CreateSubaccountResponse>>(
            (envIO, env) => env.Client.Post(($"/api/{env.Version}/subaccounts"), request, envIO.Token)
                .MapAsync(msg => ToResponse<SubaccountErrorResponse, CreateSubaccountResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveSubaccountResponse>>
        RetrieveSubaccount(int id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveSubaccountResponse>>(
            (envIO, env) => env.Client.Get<RetrieveSubaccountResponse>(($"/api/{env.Version}/subaccounts/{id}"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<SubaccountErrorResponse, UpdateSubaccountResponse>> 
        UpdateSubaccount(int id, UpdateSubaccount request)
    {
        return Eff.lift<SparkPostEnvironment, Either<SubaccountErrorResponse, UpdateSubaccountResponse>>(
            (envIO, env) => env.Client.Put(($"/api/{env.Version}/subaccounts/{id}"), request, envIO.Token)
                .MapAsync(msg => ToResponse<SubaccountErrorResponse, UpdateSubaccountResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListSubaccountsResponse>> 
        ListSubaccounts ()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListSubaccountsResponse>>(
            (envIO, env) => env.Client.Get<ListSubaccountsResponse>(($"/api/{env.Version}/subaccounts"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveSubaccountsSummaryResponse>> 
        RetrieveSubaccountsSummary()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveSubaccountsSummaryResponse>>(
            (envIO, env) => env.Client.Get<RetrieveSubaccountsSummaryResponse>(($"/api/{env.Version}/subaccounts/summary"), envIO.Token)
            );
    }
}