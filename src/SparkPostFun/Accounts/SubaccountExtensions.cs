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
            env => env.Client.Post(($"/api/{env.Version}/subaccounts"), request)
                .MapAsync(ToResponse<SubaccountErrorResponse, CreateSubaccountResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveSubaccountResponse>>
        RetrieveSubaccount(int id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveSubaccountResponse>>(
            env => env.Client.Get<RetrieveSubaccountResponse>(($"/api/{env.Version}/subaccounts/{id}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<SubaccountErrorResponse, UpdateSubaccountResponse>> 
        UpdateSubaccount(int id, UpdateSubaccount request)
    {
        return Eff.lift<SparkPostEnvironment, Either<SubaccountErrorResponse, UpdateSubaccountResponse>>(
            env => env.Client.Put(($"/api/{env.Version}/subaccounts/{id}"), request)
                .MapAsync(ToResponse<SubaccountErrorResponse, UpdateSubaccountResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListSubaccountsResponse>> 
        ListSubaccounts ()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListSubaccountsResponse>>(
            env => env.Client.Get<ListSubaccountsResponse>(($"/api/{env.Version}/subaccounts"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveSubaccountsSummaryResponse>> 
        RetrieveSubaccountsSummary()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveSubaccountsSummaryResponse>>(
            env => env.Client.Get<RetrieveSubaccountsSummaryResponse>(($"/api/{env.Version}/subaccounts/summary"))
            );
    }
}