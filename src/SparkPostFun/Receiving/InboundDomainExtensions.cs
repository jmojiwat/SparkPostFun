using System.Threading.Tasks;
using LanguageExt;
using static LanguageExt.Prelude;

namespace SparkPostFun.Receiving;

public static class InboundDomainExtensions
{
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> CreateInboundDomain(
        CreateInboundDomainRequest request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            env => env.Client.Post(($"/api/{env.Version}/inbound-domains"), request)
                .MapAsync(ClientExtensions.ToResponse<Unit>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveInboundDomainResponse>>
        RetrieveInboundDomain(string domain)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveInboundDomainResponse>>(
            env => env.Client.Get<RetrieveInboundDomainResponse>(($"/api/{env.Version}/inbound-domains/{domain}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteInboundDomain(string domain)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            env => env.Client.Delete(($"/api/{env.Version}/inbound-domains/{domain}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListInboundDomainsResponse>>
        ListInboundDomains()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListInboundDomainsResponse>>(
            env => env.Client.Get<ListInboundDomainsResponse>(($"/api/{env.Version}/inbound-domains"))
            );
    }
}