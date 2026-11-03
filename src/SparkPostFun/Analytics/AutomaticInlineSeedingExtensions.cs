using System.Threading.Tasks;
using LanguageExt;
using static SparkPostFun.ClientExtensions;
using static LanguageExt.Prelude;

namespace SparkPostFun.Analytics;

public static class AutomaticInlineSeedingExtensions
{
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SeedConfigResponse>>
        GetSeedConfig()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SeedConfigResponse>>(
            env => env.Client.Get<SeedConfigResponse>(($"/api/{env.Version}/inline-seeds/config"))
            );
    }
    
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SeedConfigResponse>>
        CreateSeedConfig(SeedConfig request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SeedConfigResponse>>(
            env => env.Client.Post(($"/api/{env.Version}/inline-seeds/config"), request)
                .MapAsync(ToResponse<SeedConfigResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SeedConfigResponse>> 
        UpdateSeedConfig(string id, SeedConfig request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SeedConfigResponse>>(
            env => env.Client.Put(($"/api/{env.Version}/inline-seeds/config"), request)
                .MapAsync(ToResponse<SeedConfigResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListActiveCampaignsResponse>>
        ListActiveCampaigns()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListActiveCampaignsResponse>>(
            env => env.Client.Get<ListActiveCampaignsResponse>(($"/api/{env.Version}/inline-seeds/status"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListActiveCampaignsResponse>>
        ListActiveCampaigns(int subaccountId)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListActiveCampaignsResponse>>(
            env => env.Client.GetWithSubaccount<ListActiveCampaignsResponse>(($"/api/{env.Version}/inline-seeds/status"), subaccountId)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, CheckCampainStatusResponse>>
        CheckCampaignStatus(string id, string sendingDomain)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CheckCampainStatusResponse>>(
            env => env.Client.Get<CheckCampainStatusResponse>(($"/api/{env.Version}/inline-seeds/status?id={id}&sending_domain={sendingDomain}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SeedOptionsResponse>>
        GetOptions()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SeedOptionsResponse>>(
            env => env.Client.Get<SeedOptionsResponse>(($"/api/{env.Version}/inline-seeds/options"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SubaccountSeedOptionsResponse>>
        GetSubaccountOptions(int subaccountId)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SubaccountSeedOptionsResponse>>(
            env => env.Client.GetWithSubaccount<SubaccountSeedOptionsResponse>(($"/api/{env.Version}/inline-seeds/options"), subaccountId)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> 
        UpdateOptions(bool enabled)
    {
        var request = new UpdateOptions { Enabled = enabled };
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            env => env.Client.Put(($"/api/{env.Version}/inline-seeds/options"), request)
                .MapAsync(ToResponse<Unit>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>>
        UpdateSubaccountOptions(bool enabled, int subaccountId)
    {
        var request = new UpdateOptions { Enabled = enabled };
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            env => env.Client.PutWithSubaccount(($"/api/{env.Version}/inline-seeds/options"), request, subaccountId)
                .MapAsync(ToResponse<Unit>)
            );
    }

}