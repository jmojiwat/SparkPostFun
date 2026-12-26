using System.Collections.Specialized;
using System.Collections.Generic;
using LanguageExt;
using static SparkPostFun.ClientExtensions;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;

namespace SparkPostFun.Sending
{
    public static class TrackingDomainExtensions
    {
        public static Eff<SparkPostEnvironment, Either<ErrorResponse, CreateTrackingDomainResponse>>
            CreateTrackingDomain(CreateTrackingDomain request)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CreateTrackingDomainResponse>>(
                (envIO, env) => env.Client.Post($"/api/{env.Version}/tracking-domains", request, envIO.Token)
                    .MapAsync(msg => ToResponse<CreateTrackingDomainResponse>(msg, envIO.Token))
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteTrackingDomain(string domain)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
                (envIO, env) => env.Client.Delete($"/api/{env.Version}/tracking-domains/{EscapePath(domain)}", envIO.Token)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListTrackingDomainsResponse>>
            ListTrackingDomains() =>
            ListTrackingDomains(null, null);

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListTrackingDomainsResponse>>
            ListTrackingDomains(bool? @default, IList<int>? subaccounts)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListTrackingDomainsResponse>>(
                (envIO, env) =>
                {
                    var collection = new NameValueCollection();
                    AddIfNotNull("default", @default, collection);
                    AddIfNotEmpty("subaccounts", subaccounts, collection);
                    return env.Client.Get<ListTrackingDomainsResponse>(WithQueryString($"/api/{env.Version}/tracking-domains", collection), envIO.Token);
                });
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveTrackingDomainResponse>>
            RetrieveTrackingDomain(string domain)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveTrackingDomainResponse>>(
                (envIO, env) => env.Client.Get<RetrieveTrackingDomainResponse>($"/api/{env.Version}/tracking-domains/{EscapePath(domain)}", envIO.Token)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateTrackingDomainResponse>>
            UpdateTrackingDomain(string domain, UpdateTrackingDomain request)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateTrackingDomainResponse>>(
                (envIO, env) => env.Client.Put($"/api/{env.Version}/tracking-domains/{EscapePath(domain)}", request, envIO.Token)
                    .MapAsync(msg => ToResponse<UpdateTrackingDomainResponse>(msg, envIO.Token))
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, VerifyTrackingDomainResponse>>
            VerifyTrackingDomain(string domain)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, VerifyTrackingDomainResponse>>(
                (envIO, env) => env.Client.Post($"/api/{env.Version}/tracking-domains/{EscapePath(domain)}/verify", envIO.Token)
                    .MapAsync(msg => ToResponse<VerifyTrackingDomainResponse>(msg, envIO.Token))
            );
        }

        /// <summary>
        /// Checks whether the tracking domain can use a SparkPost managed TLS certificate. Changes nothing.
        /// </summary>
        public static Eff<SparkPostEnvironment, Either<ErrorResponse, CheckTrackingDomainCertificateResponse>>
            CheckTrackingDomainCertificate(string domain)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CheckTrackingDomainCertificateResponse>>(
                (envIO, env) => env.Client.Post($"/api/{env.Version}/tracking-domains/{EscapePath(domain)}/certificate/check", envIO.Token)
                    .MapAsync(msg => ToResponse<CheckTrackingDomainCertificateResponse>(msg, envIO.Token))
            );
        }

        /// <summary>
        /// Enables a SparkPost managed TLS certificate. Issuance is asynchronous; poll
        /// <see cref="RetrieveTrackingDomain"/> until status.tls_status is "valid".
        /// </summary>
        public static Eff<SparkPostEnvironment, Either<ErrorResponse, EnableTrackingDomainCertificateResponse>>
            EnableTrackingDomainCertificate(string domain)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, EnableTrackingDomainCertificateResponse>>(
                (envIO, env) => env.Client.Post($"/api/{env.Version}/tracking-domains/{EscapePath(domain)}/certificate/enable", envIO.Token)
                    .MapAsync(msg => ToResponse<EnableTrackingDomainCertificateResponse>(msg, envIO.Token))
            );
        }
    }
}
