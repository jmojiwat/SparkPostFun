using System.Threading.Tasks;
using LanguageExt;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;
using static LanguageExt.Prelude;

namespace SparkPostFun.Receiving;

public static class InboundDomainExtensions
{
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> CreateInboundDomain(
        CreateInboundDomainRequest request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) => env.Client.Post(($"/api/{env.Version}/inbound-domains"), request, envIO.Token)
                .MapAsync(msg => ClientExtensions.ToResponse<Unit>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveInboundDomainResponse>>
        RetrieveInboundDomain(string domain)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveInboundDomainResponse>>(
            (envIO, env) => env.Client.Get<RetrieveInboundDomainResponse>(($"/api/{env.Version}/inbound-domains/{EscapePath(domain)}"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteInboundDomain(string domain)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) => env.Client.Delete(($"/api/{env.Version}/inbound-domains/{EscapePath(domain)}"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListInboundDomainsResponse>>
        ListInboundDomains()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListInboundDomainsResponse>>(
            (envIO, env) => env.Client.Get<ListInboundDomainsResponse>(($"/api/{env.Version}/inbound-domains"), envIO.Token)
            );
    }
}