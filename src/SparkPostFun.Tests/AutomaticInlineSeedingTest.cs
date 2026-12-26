using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using AutoFixture;
using AutoFixture.Xunit3;
using Shouldly;
using Shouldly.LanguageExt;
using Microsoft.Extensions.Configuration;
using SparkPostFun.Analytics;
using Xunit;
using LanguageExt;

namespace SparkPostFun.Tests;

[Trait("Category", "Live")]
public class AutomaticInlineSeedingTest
{
    [Theory(Skip = "The Automatic Inline Seeding API is available to the SparkPost Deliverability Add-On customers only."), AutomaticInlineSeedingAutoData]
    public async Task GetSeedingConfig_returns_expected_result(SparkPostEnvironment env)
    {
        var response = await AutomaticInlineSeedingExtensions.GetSeedConfig().RunUnsafeAsync(env);

        response.ShouldBeRight(s => s.Results.Configs.ShouldNotBeEmpty());
    }
    
    [Theory(Skip = "The Automatic Inline Seeding API is available to the SparkPost Deliverability Add-On customers only."), AutomaticInlineSeedingAutoData]
    public async Task ListActiveCampaigns_returns_expected_result(SparkPostEnvironment env)
    {
        var response = await AutomaticInlineSeedingExtensions.ListActiveCampaigns().RunUnsafeAsync(env);

        response.ShouldBeRight();
    }
    
    [Theory(Skip = "The Automatic Inline Seeding API is available to the SparkPost Deliverability Add-On customers only."), AutomaticInlineSeedingAutoData]
    public async Task GetOptions_returns_expected_result(SparkPostEnvironment env)
    {
        var response = await AutomaticInlineSeedingExtensions.GetOptions().RunUnsafeAsync(env);

        response.ShouldBeRight();
    }
    
    private class AutomaticInlineSeedingAutoDataAttribute()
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