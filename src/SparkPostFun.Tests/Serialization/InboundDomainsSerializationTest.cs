using System.Linq;
using System.Text.Json;
using Shouldly;

using SparkPostFun.Infrastructure;
using SparkPostFun.Receiving;
using Xunit;

namespace SparkPostFun.Tests.Serialization
{
    public class InboundDomainsSerializationTest
    {
        [Fact]
        public void Example1_request_returns_expected_result()
        {
            var request = new InboundDomain
            {
                Domain = "indbound.example.com"
            };

            const string json =
                """
                {
                  "domain": "indbound.example.com"
                }
                """;

            var response = JsonSerializer.Deserialize<InboundDomain>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());

            response.ShouldBeEquivalentTo(request);
        }

        [Fact]
        public void RetrieveSendingDomain_response_returns_expected_result()
        {
            const string json =
                """
                {
                  "results": {
                    "domain": "indbound.example.com"
                  }
                }
                """;

            var response = JsonSerializer.Deserialize<RetrieveInboundDomainResponse>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());

            response!.Results.Domain.ShouldBe("indbound.example.com");
        }

        [Fact]
        public void ListTrackingDomains_response_returns_expected_result()
        {
            const string json = 
                """
                {
                  "results": [
                    {
                      "domain": "indbound.example.com"
                    },
                    {
                      "domain": "inbounddomain2.test.com"
                    }
                  ]
                }
                """;

            var response = JsonSerializer.Deserialize<ListInboundDomainsResponse>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());

            response!.Results!.Count.ShouldBe(2);
            response!.Results.First().Domain.ShouldBe("indbound.example.com");
        }
    
        [Fact]
        public void CreateInboundDomain_request_returns_expected_result()
        {
            var request = new CreateInboundDomainRequest("indbound.example.com");

            var json = JsonSerializer.Serialize(request, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());
            /* expected
                {
                  "domain": "indbound.example.com"
                }
            */

            var obj = JsonSerializer.Deserialize<JsonElement>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());
        obj.GetProperty("domain").GetString().ShouldBe("indbound.example.com");
        }

    }
}