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
            env => env.Client.Post(($"/api/{env.Version}/ip-pools"), request)
                .MapAsync(ToResponse<CreateIpPoolResponse>)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteIpPool(string id)
        {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            env => env.Client.Delete(($"/api/{env.Version}/ip-pools/{EscapePath(id)}"))
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListIpPoolsResponse>> ListIpPools()
        {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListIpPoolsResponse>>(
            env => env.Client.Get<ListIpPoolsResponse>(($"/api/{env.Version}/ip-pools"))
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveIpPoolResponse>> RetrieveIpPool(string id)
        {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveIpPoolResponse>>(
            env => env.Client.Get<RetrieveIpPoolResponse>(($"/api/{env.Version}/ip-pools/{EscapePath(id)}"))
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateIpPoolResponse>> UpdateIpPool(string id, UpdateIpPool request)
        {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateIpPoolResponse>>(
            env => env.Client.Put(($"/api/{env.Version}/ip-pools/{EscapePath(id)}"), request)
                .MapAsync(ToResponse<UpdateIpPoolResponse>)
            );
        }
    }
}