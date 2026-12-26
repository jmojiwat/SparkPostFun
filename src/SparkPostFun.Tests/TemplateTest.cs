using System.Net.Http;
using System.Threading.Tasks;
using AutoFixture;
using AutoFixture.Xunit3;
using Shouldly;
using Shouldly.LanguageExt;
using Microsoft.Extensions.Configuration;
using SparkPostFun.Sending;
using Xunit;
using static System.Reflection.Assembly;
using LanguageExt;

namespace SparkPostFun.Tests;

[Trait("Category", "Live")]
public class TemplateTest
{
    [Fact]
    public void ParseTemplateContentFrom_with_SenderAddress_returns_expected_result()
    {
        var sender = new SenderAddress("abc@example.com");
        var template = new TemplateContent
        {
            From = sender
        };
        
        var result = TemplateExtensions.ParseTemplateContentFrom(template);
        
        result.ShouldBe(new SenderAddress("abc@example.com"));
    }
    
    [Fact]
    public void ParseTemplateContentFrom_with_string_returns_expected_result()
    {
        var template = new TemplateContent
        {
            From = "abc@example.com"
        };
        
        var result = TemplateExtensions.ParseTemplateContentFrom(template);
        
        result.ShouldBe(new SenderAddress("abc@example.com"));
    }
    
    [Theory, TemplateAutoData]
    public async Task ListTemplates_returns_expected_result(SparkPostEnvironment env)
    {
        var response = await TemplateExtensions.ListTemplates().RunUnsafeAsync(env);

        response.ShouldBeRight();
    }

    private class TemplateAutoDataAttribute : AutoDataAttribute
    {
        public TemplateAutoDataAttribute() : base(() => new Fixture().Customize(new Customization()))
        {
        }
    }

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