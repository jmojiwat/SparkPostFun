using System.Net.Http;
using System.Threading.Tasks;
using AutoFixture;
using AutoFixture.Xunit3;
using Shouldly.LanguageExt;
using Microsoft.Extensions.Configuration;
using SparkPostFun.Sending;
using Xunit;
using static System.Reflection.Assembly;
using LanguageExt;

namespace SparkPostFun.Tests;

[Trait("Category", "Live")]
public class AbTestingTest
{
    [Theory, AbTestingAutoData]
    public async Task ListAbTests_returns_expected_result(SparkPostEnvironment env)
    {
        var response = await AbTestingExtensions.ListAbTests().RunUnsafeAsync(env);

        response.ShouldBeRight();
    }

    private class AbTestingAutoDataAttribute()
        : AutoDataAttribute(() => new Fixture().Customize(new Customization()));

    private class Customization : ICustomization
    {
        public void Customize(IFixture fixture)
        {
            fixture.Register(() =>
            {
                var configuration = new ConfigurationBuilder()
                    .AddUserSecrets(GetExecutingAssembly())
                    .Build();

                var apiKey = configuration.GetSection("SparkPost:ApiKey").Value ?? string.Empty;
                var httpClient = new HttpClient();

                var env = SparkPostEnvironmentExtension.InitializeEnvironment(httpClient, apiKey);
                return env;
            });
        }
    }
}