using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using AutoFixture;
using AutoFixture.Xunit3;
using Shouldly;

using Shouldly.LanguageExt;
using Microsoft.Extensions.Configuration;
using SparkPostFun.Receiving;
using Xunit;
using LanguageExt;

namespace SparkPostFun.Tests;

[Trait("Category", "Live")]
public class InboundDomainTest
{
    [Theory, InboundDomainAutoData]
    public async Task CreateInboundDomain_returns_expected_result(SparkPostEnvironment env)
    {
        var request = new CreateInboundDomainRequest("indbound.example.com");
        var response = await InboundDomainExtensions.CreateInboundDomain(request).RunUnsafeAsync(env);

        response.ShouldBeRight();
    }

    [Theory, InboundDomainAutoData]
    public async Task RetrieveInboundDomain_returns_expected_result(SparkPostEnvironment env)
    {
        var response = await InboundDomainExtensions.RetrieveInboundDomain("indbound.example.com").RunUnsafeAsync(env);
response.ShouldBeRight();
        response.IfRight(r => r.Results.Domain.ShouldNotBeEmpty());
    }

    [Theory, InboundDomainAutoData]
    public async Task DeleteInboundDomain_returns_expected_result(SparkPostEnvironment env)
    {
        var response = await InboundDomainExtensions.DeleteInboundDomain("indbound.example.com").RunUnsafeAsync(env);

        response.ShouldBeRight();
    }

    [Theory, InboundDomainAutoData]
    public async Task ListInboundDomains_returns_expected_result(SparkPostEnvironment env)
    {
        var response = await InboundDomainExtensions.ListInboundDomains().RunUnsafeAsync(env);
response.ShouldBeRight();
        response.IfRight(r => r.Results.ShouldBeEmpty());
    }

    private class InboundDomainAutoDataAttribute()
        : AutoDataAttribute(() => new Fixture().Customize(new Customization()));

    private class Customization : ICustomization
    {
        public void Customize(IFixture fixture)
        {
            fixture.Register(() =>
            {
                var configuration = new ConfigurationBuilder()
                    .AddUserSecrets(Assembly.GetExecutingAssembly())
                    .Build();

                var apiKey = configuration.GetSection("SparkPost:ApiKey").Value ?? string.Empty;
                var httpClient = new HttpClient();

                var env = SparkPostEnvironmentExtension.InitializeEnvironment(httpClient, apiKey);
                return env;
            });
        }
    }

}