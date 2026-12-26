using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using AutoFixture;
using AutoFixture.Xunit3;
using Shouldly.LanguageExt;
using Microsoft.Extensions.Configuration;
using SparkPostFun.Sending;
using Xunit;
using LanguageExt;

namespace SparkPostFun.Tests;

[Trait("Category", "Live")]
public class SendingDomainTest
{
    [Theory, SendingDomainAutoData]
    public async Task ListSendingDomains_returns_expected_result(SparkPostEnvironment env)
    {
        var response = await SendingDomainExtensions.ListSendingDomains().RunUnsafeAsync(env);

        response.ShouldBeRight();
    }
    
    private class SendingDomainAutoDataAttribute()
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