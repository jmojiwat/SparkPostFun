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
            (envIO, env) => env.Client.Post($"/api/{env.Version}/sending-domains", request, envIO.Token)
                .MapAsync(msg => ToResponse<CreateSendingDomainResponse>(msg, envIO.Token))
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteSendingDomain(string domain)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) => env.Client.Delete($"/api/{env.Version}/sending-domains/{EscapePath(domain)}", envIO.Token)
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
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListSendingDomainsResponse>>(
            (envIO, env) =>
            {
                var collection = ToQueryCollection(filter);
                return env.Client.Get<ListSendingDomainsResponse>(WithQueryString($"/api/{env.Version}/sending-domains", collection), envIO.Token);
            });
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveSendingDomainResponse>>
        RetrieveSendingDomain(string domain)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveSendingDomainResponse>>(
            (envIO, env) => env.Client.Get<RetrieveSendingDomainResponse>($"/api/{env.Version}/sending-domains/{EscapePath(domain)}", envIO.Token)
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateSendingDomainResponse>>
        UpdateSendingDomain(string domain, UpdateSendingDomain request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateSendingDomainResponse>>(
            (envIO, env) => env.Client.Put($"/api/{env.Version}/sending-domains/{EscapePath(domain)}", request, envIO.Token)
                .MapAsync(msg => ToResponse<UpdateSendingDomainResponse>(msg, envIO.Token))
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, VerifySendingDomainResponse>>
        VerifySendingDomain(string domain, VerifySendingDomain request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, VerifySendingDomainResponse>>(
            (envIO, env) => env.Client.Post($"/api/{env.Version}/sending-domains/{EscapePath(domain)}/verify", request, envIO.Token)
                .MapAsync(msg => ToResponse<VerifySendingDomainResponse>(msg, envIO.Token))
        );
    }

    // DKIM keys (additional keys alongside the default key, e.g. for rotation).

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListDkimKeysResponse>> ListDkimKeys(string domain)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListDkimKeysResponse>>(
            (envIO, env) => env.Client.Get<ListDkimKeysResponse>(DkimKeysPath(env, domain), envIO.Token)
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>> CreateDkimKey(string domain, CreateDkimKey request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>>(
            (envIO, env) => env.Client.Post(DkimKeysPath(env, domain), request, envIO.Token)
                .MapAsync(msg => ToResponse<DkimKeyResponse>(msg, envIO.Token))
        );
    }

    /// <param name="keyId">The key id, or "default" for the domain's default key.</param>
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>> RetrieveDkimKey(string domain, string keyId)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>>(
            (envIO, env) => env.Client.Get<DkimKeyResponse>($"{DkimKeysPath(env, domain)}/{EscapePath(keyId)}", envIO.Token)
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>> UpdateDkimKey(string domain, string keyId, UpdateDkimKey request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>>(
            (envIO, env) => env.Client.Put($"{DkimKeysPath(env, domain)}/{EscapePath(keyId)}", request, envIO.Token)
                .MapAsync(msg => ToResponse<DkimKeyResponse>(msg, envIO.Token))
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteDkimKey(string domain, string keyId)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) => env.Client.Delete($"{DkimKeysPath(env, domain)}/{EscapePath(keyId)}", envIO.Token)
        );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>> VerifyDkimKey(string domain, string keyId)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, DkimKeyResponse>>(
            (envIO, env) => env.Client.Post($"{DkimKeysPath(env, domain)}/{EscapePath(keyId)}/verify", envIO.Token)
                .MapAsync(msg => ToResponse<DkimKeyResponse>(msg, envIO.Token))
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
