using System.Threading.Tasks;
using LanguageExt;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;
using static SparkPostFun.ClientExtensions;
using static LanguageExt.Prelude;

namespace SparkPostFun.Sending
{
    public static class IpPoolExtensions
    {
        public static Eff<SparkPostEnvironment, Either<ErrorResponse, CreateIpPoolResponse>> CreateIpPool(CreateIpPool request)
        {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CreateIpPoolResponse>>(
            (envIO, env) => env.Client.Post(($"/api/{env.Version}/ip-pools"), request, envIO.Token)
                .MapAsync(msg => ToResponse<CreateIpPoolResponse>(msg, envIO.Token))
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteIpPool(string id)
        {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) => env.Client.Delete(($"/api/{env.Version}/ip-pools/{EscapePath(id)}"), envIO.Token)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListIpPoolsResponse>> ListIpPools()
        {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListIpPoolsResponse>>(
            (envIO, env) => env.Client.Get<ListIpPoolsResponse>(($"/api/{env.Version}/ip-pools"), envIO.Token)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveIpPoolResponse>> RetrieveIpPool(string id)
        {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveIpPoolResponse>>(
            (envIO, env) => env.Client.Get<RetrieveIpPoolResponse>(($"/api/{env.Version}/ip-pools/{EscapePath(id)}"), envIO.Token)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateIpPoolResponse>> UpdateIpPool(string id, UpdateIpPool request)
        {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateIpPoolResponse>>(
            (envIO, env) => env.Client.Put(($"/api/{env.Version}/ip-pools/{EscapePath(id)}"), request, envIO.Token)
                .MapAsync(msg => ToResponse<UpdateIpPoolResponse>(msg, envIO.Token))
            );
        }
    }
}