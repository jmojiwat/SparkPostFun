using System.Collections.Specialized;
using LanguageExt;
using static SparkPostFun.ClientExtensions;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;

namespace SparkPostFun.Sending;

public static class SendingDomainExtensions
{
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, CreateSendingDomainResponse>>
        CreateSendingDomain(CreateSendingDomain request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CreateSendingDomainResponse>>(
            env => env.Client.Post($"/api/{env.Version}/sending-domains", request)
                .MapAsync(ToResponse<CreateSendingDomainResponse>)
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteSendingDomain(string domain)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            env => env.Client.Delete($"/api/{env.Version}/sending-domains/{EscapePath(domain)}")
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListSendingDomainsResponse>>
        ListSendingDomains()
    {
        return ListSendingDomains(new SendingDomainsFilter());
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListSendingDomainsResponse>>
        ListSendingDomains(SendingDomainsFilter filter)
    {
        var collection = ToQueryCollection(filter);

        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListSendingDomainsResponse>>(
            env => env.Client.Get<ListSendingDomainsResponse>(WithQueryString($"/api/{env.Version}/sending-domains", collection))
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveSendingDomainResponse>>
        RetrieveSendingDomain(string domain)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveSendingDomainResponse>>(
            env => env.Client.Get<RetrieveSendingDomainResponse>($"/api/{env.Version}/sending-domains/{EscapePath(domain)}")
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateSendingDomainResponse>>
        UpdateSendingDomain(string domain, UpdateSendingDomain request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateSendingDomainResponse>>(
            env => env.Client.Put($"/api/{env.Version}/sending-domains/{EscapePath(domain)}", request)
                .MapAsync(ToResponse<UpdateSendingDomainResponse>)
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, VerifySendingDomainResponse>>
        VerifySendingDomain(string domain, VerifySendingDomain request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, VerifySendingDomainResponse>>(
            env => env.Client.Post($"/api/{env.Version}/sending-domains/{EscapePath(domain)}/verify", request)
                .MapAsync(ToResponse<VerifySendingDomainResponse>)
        );
    }

    // DKIM keys (additional keys alongside the default key, e.g. for rotation).

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListDkimKeysResponse>> ListDkimKeys(string domain)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListDkimKeysResponse>>(
            env => env.Client.Get<ListDkimKeysResponse>(DkimKeysPath(env, domain))
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>> CreateDkimKey(string domain, CreateDkimKey request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>>(
            env => env.Client.Post(DkimKeysPath(env, domain), request)
                .MapAsync(ToResponse<DkimKeyResponse>)
        );
    }

    /// <param name="keyId">The key id, or "default" for the domain's default key.</param>
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>> RetrieveDkimKey(string domain, string keyId)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>>(
            env => env.Client.Get<DkimKeyResponse>($"{DkimKeysPath(env, domain)}/{EscapePath(keyId)}")
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>> UpdateDkimKey(string domain, string keyId, UpdateDkimKey request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>>(
            env => env.Client.Put($"{DkimKeysPath(env, domain)}/{EscapePath(keyId)}", request)
                .MapAsync(ToResponse<DkimKeyResponse>)
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteDkimKey(string domain, string keyId)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            env => env.Client.Delete($"{DkimKeysPath(env, domain)}/{EscapePath(keyId)}")
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>> VerifyDkimKey(string domain, string keyId)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>>(
            env => env.Client.Post($"{DkimKeysPath(env, domain)}/{EscapePath(keyId)}/verify")
                .MapAsync(ToResponse<DkimKeyResponse>)
        );
    }

    private static string DkimKeysPath(SparkPostEnvironment env, string domain) =>
        $"/api/{env.Version}/sending-domains/{EscapePath(domain)}/dkim-keys";

    private static NameValueCollection ToQueryCollection(SendingDomainsFilter filter)
    {
        var collection = new NameValueCollection();

        AddIfNotNull("ownership_verified", filter.OwnershipVerified, collection);
        AddIfNotNull("dkim_status", filter.DkimStatus, collection);
        AddIfNotNull("cname_status", filter.CnameStatus, collection);
        AddIfNotNull("mx_status", filter.MxStatus, collection);
        AddIfNotNull("abuse_at_status", filter.AbuseAtStatus, collection);
        AddIfNotNull("postmaster_at_status", filter.PostmasterAtStatus, collection);
        AddIfNotNull("compliance_status", filter.ComplianceStatus, collection);
        AddIfNotNull("is_default_bounce_domain", filter.IsDefaultBounceDomain, collection);

        return collection;
    }
}
