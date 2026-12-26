using System.Net.Http;
using System.Threading.Tasks;
using LanguageExt;
using Shouldly;
using SparkPostFun.Accounts;
using Xunit;

namespace SparkPostFun.Tests.Http;

public class AccountsRequestTest
{
    [Fact]
    public async Task RetrieveAccount_without_include_has_no_query_string()
    {
        var (env, handler) = Stub.Environment();

        await AccountExtensions.RetrieveAccount().RunUnsafeAsync(env);

        handler.LastRequest.Method.ShouldBe(HttpMethod.Get);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/account");
    }

    [Fact]
    public async Task RetrieveAccount_with_include_url_encodes_value()
    {
        var (env, handler) = Stub.Environment();

        await AccountExtensions.RetrieveAccount("usage,pending cancellation").RunUnsafeAsync(env);

        handler.LastRequest.Uri.AbsolutePath.ShouldBe("/api/v1/account");
        handler.LastRequest.Uri.Query.ShouldBe("?include=usage%2Cpending+cancellation");
    }

    [Fact]
    public async Task UpdateAccount_puts_to_account_id()
    {
        var (env, handler) = Stub.Environment();

        await AccountExtensions.UpdateAccount(42, new UpdateAccount { CompanyName = "Acme" }).RunUnsafeAsync(env);

        handler.LastRequest.Method.ShouldBe(HttpMethod.Put);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/account/42");
        handler.LastRequest.Body!.ShouldContain("\"company_name\": \"Acme\"");
    }

    [Fact]
    public async Task Subaccount_functions_use_expected_methods_and_paths()
    {
        var (env, handler) = Stub.Environment();

        await SubaccountExtensions.ListSubaccounts().RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Get);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/subaccounts");

        await SubaccountExtensions.RetrieveSubaccount(7).RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Get);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/subaccounts/7");

        await SubaccountExtensions.RetrieveSubaccountsSummary().RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Get);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/subaccounts/summary");

        await SubaccountExtensions.CreateSubaccount(new CreateSubaccount("Sub") { KeyLabel = "Primary" }).RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Post);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/subaccounts");

        await SubaccountExtensions.UpdateSubaccount(7, new UpdateSubaccount { Name = "Updated" }).RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Put);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/subaccounts/7");
    }

    [Fact]
    public async Task DataPrivacy_functions_post_to_expected_endpoints()
    {
        var (env, handler) = Stub.Environment();

        var rtbf = new AddDataPrivacy(new[] { "user@example.com" });
        await DataPrivacyExtensions.AddRequestToBeForgotten(rtbf).RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Post);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/data-privacy/rtbf-request");

        await DataPrivacyExtensions.AddOptOut(rtbf).RunUnsafeAsync(env);
        handler.LastRequest.Method.ShouldBe(HttpMethod.Post);
        handler.LastRequest.PathAndQuery.ShouldBe("/api/v1/data-privacy/opt-out-request");
    }
}
