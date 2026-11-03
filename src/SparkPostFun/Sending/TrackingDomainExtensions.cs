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
                env => env.Client.Post($"/api/{env.Version}/tracking-domains", request)
                    .MapAsync(ToResponse<CreateTrackingDomainResponse>)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteTrackingDomain(string domain)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
                env => env.Client.Delete($"/api/{env.Version}/tracking-domains/{EscapePath(domain)}")
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListTrackingDomainsResponse>>
            ListTrackingDomains() =>
            ListTrackingDomains(null, null);

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListTrackingDomainsResponse>>
            ListTrackingDomains(bool? @default, IList<int> subaccounts)
        {
            var collection = new NameValueCollection();
            AddIfNotNull("default", @default, collection);
            AddIfNotEmpty("subaccounts", subaccounts, collection);

            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListTrackingDomainsResponse>>(
                env => env.Client.Get<ListTrackingDomainsResponse>(WithQueryString($"/api/{env.Version}/tracking-domains", collection))
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveTrackingDomainResponse>>
            RetrieveTrackingDomain(string domain)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveTrackingDomainResponse>>(
                env => env.Client.Get<RetrieveTrackingDomainResponse>($"/api/{env.Version}/tracking-domains/{EscapePath(domain)}")
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateTrackingDomainResponse>>
            UpdateTrackingDomain(string domain, UpdateTrackingDomain request)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateTrackingDomainResponse>>(
                env => env.Client.Put($"/api/{env.Version}/tracking-domains/{EscapePath(domain)}", request)
                    .MapAsync(ToResponse<UpdateTrackingDomainResponse>)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, VerifyTrackingDomainResponse>>
            VerifyTrackingDomain(string domain)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, VerifyTrackingDomainResponse>>(
                env => env.Client.Post($"/api/{env.Version}/tracking-domains/{EscapePath(domain)}/verify")
                    .MapAsync(ToResponse<VerifyTrackingDomainResponse>)
            );
        }

        /// <summary>
        /// Checks whether the tracking domain can use a SparkPost managed TLS certificate. Changes nothing.
        /// </summary>
        public static Eff<SparkPostEnvironment, Either<ErrorResponse, CheckTrackingDomainCertificateResponse>>
            CheckTrackingDomainCertificate(string domain)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CheckTrackingDomainCertificateResponse>>(
                env => env.Client.Post($"/api/{env.Version}/tracking-domains/{EscapePath(domain)}/certificate/check")
                    .MapAsync(ToResponse<CheckTrackingDomainCertificateResponse>)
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
                env => env.Client.Post($"/api/{env.Version}/tracking-domains/{EscapePath(domain)}/certificate/enable")
                    .MapAsync(ToResponse<EnableTrackingDomainCertificateResponse>)
            );
        }
    }
}
