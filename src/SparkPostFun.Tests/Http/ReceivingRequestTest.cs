using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using LanguageExt;
using Shouldly;
using SparkPostFun.Receiving;
using Xunit;

namespace SparkPostFun.Tests.Http;

public class ReceivingRequestTest
{
    [Fact]
    public async Task InboundDomain_functions_escape_domain()
    {
        var (env, handler) = Stub.Environment(HttpStatusCode.NoContent, null);

        await InboundDomainExtensions.RetrieveInboundDomain("a/b.example.com").RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Get);
        handler.LastRequest.Uri.AbsolutePath.ShouldBe("/api/v1/inbound-domains/a%2Fb.example.com");

        await InboundDomainExtensions.DeleteInboundDomain("a/b.example.com").RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Delete);
        handler.LastRequest.Uri.AbsolutePath.ShouldBe("/api/v1/inbound-domains/a%2Fb.example.com");
    }

    [Fact]
    public async Task RelayWebhook_functions_use_expected_paths_and_escape_id()
    {
        var (env, handler) = Stub.Environment(HttpStatusCode.NoContent, null);
        var id = Guid.Parse("11111111-2222-3333-4444-555555555555");

        await RelayWebhooksExtensions.RetrieveRelayWebhook(id).RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Get);
        handler.LastRequest.PathAndQuery.ShouldBe($"/api/v1/relay-webhooks/{id}");

        await RelayWebhooksExtensions.DeleteRelayWebhook("id/with space").RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Delete);
        handler.LastRequest.Uri.AbsolutePath.ShouldBe("/api/v1/relay-webhooks/id%2Fwith%20space");

        await RelayWebhooksExtensions.ListRelayWebhooks(env.Client).RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Get);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/relay-webhooks");
    }
}
