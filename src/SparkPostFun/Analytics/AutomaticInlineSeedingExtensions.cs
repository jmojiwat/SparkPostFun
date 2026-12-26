using System;
using System.Collections.Specialized;
using System.Threading.Tasks;
using LanguageExt;
using static SparkPostFun.ClientExtensions;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;
using static LanguageExt.Prelude;

namespace SparkPostFun.Analytics;

public static class AutomaticInlineSeedingExtensions
{
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SeedConfigResponse>>
        GetSeedConfig()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SeedConfigResponse>>(
            (envIO, env) => env.Client.Get<SeedConfigResponse>(($"/api/{env.Version}/inline-seeds/config"), envIO.Token)
            );
    }
    
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SeedConfigResponse>>
        CreateSeedConfig(SeedConfig request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SeedConfigResponse>>(
            (envIO, env) => env.Client.Post(($"/api/{env.Version}/inline-seeds/config"), request, envIO.Token)
                .MapAsync(msg => ToResponse<SeedConfigResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SeedConfigResponse>>
        UpdateSeedConfig(SeedConfig request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SeedConfigResponse>>(
            (envIO, env) => env.Client.Put(($"/api/{env.Version}/inline-seeds/config"), request, envIO.Token)
                .MapAsync(msg => ToResponse<SeedConfigResponse>(msg, envIO.Token))
            );
    }

    [Obsolete("Use UpdateSeedConfig(SeedConfig) instead; SparkPost supports only one seed config per account.")]
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SeedConfigResponse>>
        UpdateSeedConfig(string id, SeedConfig request) =>
        UpdateSeedConfig(request);

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListActiveCampaignsResponse>>
        ListActiveCampaigns()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListActiveCampaignsResponse>>(
            (envIO, env) => env.Client.Get<ListActiveCampaignsResponse>(($"/api/{env.Version}/inline-seeds/status"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListActiveCampaignsResponse>>
        ListActiveCampaigns(int subaccountId)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListActiveCampaignsResponse>>(
            (envIO, env) => env.Client.GetWithSubaccount<ListActiveCampaignsResponse>(($"/api/{env.Version}/inline-seeds/status"), subaccountId, envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, CheckCampainStatusResponse>>
        CheckCampaignStatus(string id, string sendingDomain)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CheckCampainStatusResponse>>(
            (envIO, env) =>
            {
                var collection = new NameValueCollection();
                AddIfNotNull("id", id, collection);
                AddIfNotNull("sending_domain", sendingDomain, collection);
                return env.Client.Get<CheckCampainStatusResponse>(WithQueryString($"/api/{env.Version}/inline-seeds/status", collection), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SeedOptionsResponse>>
        GetOptions()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SeedOptionsResponse>>(
            (envIO, env) => env.Client.Get<SeedOptionsResponse>(($"/api/{env.Version}/inline-seeds/options"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, SubaccountSeedOptionsResponse>>
        GetSubaccountOptions(int subaccountId)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, SubaccountSeedOptionsResponse>>(
            (envIO, env) => env.Client.GetWithSubaccount<SubaccountSeedOptionsResponse>(($"/api/{env.Version}/inline-seeds/options"), subaccountId, envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> 
        UpdateOptions(bool enabled)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) =>
            {
                var request = new UpdateOptions { Enabled = enabled };
                return env.Client.Put(($"/api/{env.Version}/inline-seeds/options"), request, envIO.Token)
                    .MapAsync(msg => ToResponse<Unit>(msg, envIO.Token));
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>>
        UpdateSubaccountOptions(bool enabled, int subaccountId)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) =>
            {
                var request = new UpdateOptions { Enabled = enabled };
                return env.Client.PutWithSubaccount(($"/api/{env.Version}/inline-seeds/options"), request, subaccountId, envIO.Token)
                    .MapAsync(msg => ToResponse<Unit>(msg, envIO.Token));
            });
    }

}