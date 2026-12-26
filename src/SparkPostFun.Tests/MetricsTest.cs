using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using AutoFixture;
using AutoFixture.Xunit3;
using Shouldly.LanguageExt;
using Microsoft.Extensions.Configuration;
using SparkPostFun.Analytics;
using Xunit;
using LanguageExt;

namespace SparkPostFun.Tests
{
    [Trait("Category", "Live")]
    public class MetricsTest
    {
        [Theory, MetricsAutoData]
        public async Task AdvancedQueryJsonSchema_returns_expected_result(SparkPostEnvironment env)
        {
            var response = await MetricsExtensions.AdvancedQueryJsonSchema().RunUnsafeAsync(env);

            response.ShouldBeRight();
        }
    
        [Theory(Skip = "Available to Enterprise customers only"), MetricsAutoData]
        public async Task DiscoverabilityLinks_returns_expected_result(SparkPostEnvironment env)
        {
            var response = await MetricsExtensions.DiscoverabilityLinks().RunUnsafeAsync(env);

            response.ShouldBeRight();
        }
    
        [Theory, MetricsAutoData]
        public async Task MetricsSummary_returns_expected_result(SparkPostEnvironment env)
        {
            var today = DateTime.Today;
            var metrics = new List<Metric> { Metric.CountAccepted };

            var response = await MetricsExtensions.MetricsSummary(today, metrics).RunUnsafeAsync(env);

            response.ShouldBeRight();
        }

        [Theory, MetricsAutoData]
        public async Task IpPoolsMetrics_returns_expected_result(SparkPostEnvironment env)
        {
            var response = await MetricsExtensions.IpPoolsMetrics().RunUnsafeAsync(env);

            response.ShouldBeRight();
        }

        [Theory, MetricsAutoData]
        public async Task SendingIpsMetrics_returns_expected_result(SparkPostEnvironment env)
        {
            var response = await MetricsExtensions.SendingIpsMetrics().RunUnsafeAsync(env);

            response.ShouldBeRight();
        }

        [Theory, MetricsAutoData]
        public async Task MailboxProviderRegionsMetrics_returns_expected_result(SparkPostEnvironment env)
        {
            var response = await MetricsExtensions.MailboxProviderRegionsMetrics().RunUnsafeAsync(env);

            response.ShouldBeRight();
        }

        [Theory, MetricsAutoData]
        public async Task MailboxProvidersMetrics_returns_expected_result(SparkPostEnvironment env)
        {
            var response = await MetricsExtensions.MailboxProvidersMetrics().RunUnsafeAsync(env);

            response.ShouldBeRight();
        }
    
        [Theory, MetricsAutoData]
        public async Task CampaignsMetrics_returns_expected_result(SparkPostEnvironment env)
        {
            var response = await MetricsExtensions.CampaignsMetrics().RunUnsafeAsync(env);

            response.ShouldBeRight();
        }

        [Theory, MetricsAutoData]
        public async Task TemplatesMetrics_returns_expected_result(SparkPostEnvironment env)
        {
            var response = await MetricsExtensions.TemplatesMetrics().RunUnsafeAsync(env);

            response.ShouldBeRight();
        }
    
        [Theory, MetricsAutoData]
        public async Task DomainsMetrics_returns_expected_result(SparkPostEnvironment env)
        {
            var response = await MetricsExtensions.DomainsMetrics().RunUnsafeAsync(env);

            response.ShouldBeRight();
        }
    
        [Theory, MetricsAutoData]
        public async Task SubjectCampaignsMetrics_returns_expected_result(SparkPostEnvironment env)
        {
            var response = await MetricsExtensions.SubjectCampaignsMetrics().RunUnsafeAsync(env);

            response.ShouldBeRight();
        }

        [Theory, MetricsAutoData]
        public async Task SendingDomainsMetrics_returns_expected_result(SparkPostEnvironment env)
        {
            var response = await MetricsExtensions.SendingDomainsMetrics().RunUnsafeAsync(env);

            response.ShouldBeRight();
        }

        [Theory, MetricsAutoData]
        public async Task InboxRateMetrics_returns_expected_result(SparkPostEnvironment env)
        {
            var response = await MetricsExtensions.InboxRateMetrics(DateTime.Now).RunUnsafeAsync(env);

            response.ShouldBeRight();
        }

        private class MetricsAutoDataAttribute() : AutoDataAttribute(() => new Fixture().Customize(new Customization()));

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
}