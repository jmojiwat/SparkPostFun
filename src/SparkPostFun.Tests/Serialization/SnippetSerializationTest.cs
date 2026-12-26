using System.Text.Json;
using Shouldly;

using LanguageExt;
using SparkPostFun.Infrastructure;
using SparkPostFun.Sending;
using Xunit;

namespace SparkPostFun.Tests.Serialization
{
    public class SnippetSerializationTest
    {
        [Fact]
        public void CreateSnippet_request_returns_expected_result()
        {
            var request = new CreateSnippet("header", new SnippetContent { Html = "<b>Our cool header snippet for {{name}}</b>" })
            {
                Name = "Header snippet"
            };

            var json = JsonSerializer.Serialize(request, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());
            /* expected
                {
                  "id": "header",
                  "name": "Header snippet",
                  "content": {
                    "html": "<b>Our cool header snippet for {{name}}</b>"
                  }
                }
            */

            var obj = JsonSerializer.Deserialize<JsonElement>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());
            obj.GetProperty("id").GetString().ShouldBe("header");
            obj.GetProperty("name").GetString().ShouldBe("Header snippet");
            obj.GetProperty("content").GetProperty("html").GetString().ShouldBe("<b>Our cool header snippet for {{name}}</b>");
        }

        [Fact]
        public void CreateSnippet_response_returns_expected_result()
        {
            var json = 
                """
                {
                  "results": {
                    "id": "header"
                  }
                }
                """;

            var response = JsonSerializer.Deserialize<CreateSnippetResponse>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());

            response!.Results.Id.ShouldBe("header");
        }

        [Fact]
        public void ListSnippets_response_returns_expected_result()
        {
            var json = 
                """
                {
                  "results": [
                    {
                      "id": "header",
                      "name": "Header",
                      "shared_with_subaccount": false,
                      "created_at": "2018-10-11T19:13:29.548Z",
                      "updated_at": "2018-10-11T19:14:50.181Z"
                    },
                    {
                      "id": "footer",
                      "name": "Footer",
                      "shared_with_subaccount": true,
                      "created_at": "2018-10-05T20:21:04.853Z",
                      "updated_at": "2018-10-09T19:23:53.022Z"
                    }
                  ]
                }
                """;

            var response = JsonSerializer.Deserialize<ListSnippetsResponse>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());

            response!.Results!.Count.ShouldBe(2);
        }

        [Fact]
        public void RetrieveSnippet_response_returns_expected_result()
        {
            var json = 
                """
                {
                  "results": {
                    "id": "ourfooter",
                    "name": "Footer",
                    "content": {
                      "html": "<b>Our standard footer</b>",
                      "text": "Our standard footer",
                      "amp_html": "<b>Our standard footer</b>"
                    },
                    "created_at": "2018-10-11T19:13:29.548Z",
                    "updated_at": "2018-10-11T19:14:50.181Z",
                    "subaccount_id": 273
                  }
                }
                """;

            var response = JsonSerializer.Deserialize<RetrieveSnippetResponse>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());

            response!.Results.Id.ShouldBe("ourfooter");
        }

        [Fact]
        public void UpdateSnippet_request_returns_expected_result()
        {
            var request = new UpdateSnippet
            {
                Content = new SnippetContent
                {
                    Html = "<b>Our updated footer</b>",
                    Text = "Our updated footer",
                    AmpHtml = "<b>Our updated footer</b>"
                }
            };

            var json = JsonSerializer.Serialize(request, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());
            /* expected
                {
                  "content": {
                    "html": "<b>Our updated footer</b>",
                    "text": "Our updated footer",
                    "amp_html": "<b>Our updated footer</b>"
                  }
                }
            */

            var obj = JsonSerializer.Deserialize<JsonElement>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());
            obj.GetProperty("content").GetProperty("html").GetString().ShouldBe("<b>Our updated footer</b>");
            obj.GetProperty("content").GetProperty("text").GetString().ShouldBe("Our updated footer");
            obj.GetProperty("content").GetProperty("amp_html").GetString().ShouldBe("<b>Our updated footer</b>");
        }

        [Fact]
        public void UpdateSnippet_response_returns_expected_result()
        {
            var json = "{ }";

            var response = JsonSerializer.Deserialize<Unit>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());
        
            response!.ShouldBe(Prelude.unit);
        }
    }
}