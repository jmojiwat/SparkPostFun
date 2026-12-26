using System.Threading.Tasks;
using LanguageExt;
using static LanguageExt.Prelude;

namespace SparkPostFun.Analytics;

public static class SeedListExtensions
{
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SeedListResponse>> RetrieveSeedList()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SeedListResponse>>(
            (envIO, env) => env.Client.Get<SeedListResponse>(($"/api/{env.Version}/seeds"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SeedListResponse>>
        RetrieveSubaccountSeedList(int subaccountId)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SeedListResponse>>(
            (envIO, env) => env.Client.GetWithSubaccount<SeedListResponse>(($"/api/{env.Version}/seeds"), subaccountId, envIO.Token)
            );
    }
}