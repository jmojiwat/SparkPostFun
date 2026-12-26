using System.Threading.Tasks;
using LanguageExt;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;
using static SparkPostFun.ClientExtensions;
using static LanguageExt.Prelude;

namespace SparkPostFun.Sending
{
    public static class SendingIpExtensions
    {
        public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListSendingIpsResponse>> ListSendingIps()
        {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListSendingIpsResponse>>(
            (envIO, env) => env.Client.Get<ListSendingIpsResponse>(($"/api/{env.Version}/sending-ips"), envIO.Token)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveSendingIpResponse>> RetrieveSendingIp(string externalIp)
        {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveSendingIpResponse>>(
            (envIO, env) => env.Client.Get<RetrieveSendingIpResponse>(($"/api/{env.Version}/sending-ips/{EscapePath(externalIp)}"), envIO.Token)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateSendingIpResponse>> UpdateSendingIp(string externalIp,
            UpdateSendingIp updateSendingIp)
        {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateSendingIpResponse>>(
            (envIO, env) => env.Client.Put(($"/api/{env.Version}/sending-ips/{EscapePath(externalIp)}"), updateSendingIp, envIO.Token)
                .MapAsync(msg => ToResponse<UpdateSendingIpResponse>(msg, envIO.Token))
            );
        }
    }
}