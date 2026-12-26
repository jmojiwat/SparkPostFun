using System.Collections.Generic;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using LanguageExt;
using Microsoft.Extensions.Configuration;
using Shouldly;
using SparkPostFun.Sending;
using SparkPostFun.Tests.Http;
using Xunit;

namespace SparkPostFun.Tests.Live;

/// <summary>
/// Renders SparkPost Template Language through the content previewer (POST /utils/content-previewer).
/// Needs a real API key in user secrets (SparkPost:ApiKey). Nothing is sent or stored.
/// Exclude with: SparkPostFun.Tests.exe -trait- "Category=Live"
/// </summary>
[Trait("Category", "Live")]
public class TemplateLanguageLiveTest
{
    private static SparkPostEnvironment Environment()
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets(Assembly.GetExecutingAssembly())
            .Build();

        var apiKey = configuration.GetSection("SparkPost:ApiKey").Value ?? string.Empty;
        return SparkPostEnvironmentExtension.InitializeEnvironment(new HttpClient(), apiKey);
    }

    private static async Task<TemplateContent> Render(string html, IDictionary<string, object> data)
    {
        var request = new PreviewInlineTemplate
        {
            Content = new TemplateContent { From = "test@sparkpostbox.com", Subject = "Preview", Html = html },
            SubstitutionData = data
        };

        var response = await TemplateExtensions.PreviewInlineTemplate(request).RunUnsafeAsync(Environment());
        return response.RightValue().Results;
    }

    [Fact]
    public async Task Substitution_and_default_value_render()
    {
        var result = await Render("Hi {{name}}, {{nickname or 'diver'}}!",
            new Dictionary<string, object> { ["name"] = "Natalie" });

        result.Html.ShouldBe("Hi Natalie, diver!");
    }

    [Fact]
    public async Task If_else_renders_expected_branch()
    {
        const string html = "{{if paid}}Paid{{else}}Unpaid{{end}}";

        (await Render(html, new Dictionary<string, object> { ["paid"] = true })).Html.ShouldBe("Paid");
        (await Render(html, new Dictionary<string, object> { ["paid"] = false })).Html.ShouldBe("Unpaid");
    }

    [Fact]
    public async Task Each_loop_and_nested_objects_render()
    {
        var data = new Dictionary<string, object>
        {
            ["booking"] = new Dictionary<string, object> { ["resort"] = "Sipadan" },
            ["dives"] = new List<object>
            {
                new Dictionary<string, object> { ["site"] = "Barracuda Point" },
                new Dictionary<string, object> { ["site"] = "Turtle Cavern" }
            }
        };

        var result = await Render("{{booking.resort}}:{{each dives}} {{loop_var.site}};{{end}}", data);

        result.Html.ShouldBe("Sipadan: Barracuda Point; Turtle Cavern;");
    }

    [Fact]
    public async Task Double_braces_escape_html_and_triple_braces_do_not()
    {
        var data = new Dictionary<string, object> { ["note"] = "<b>bold</b>" };

        (await Render("{{note}}", data)).Html.ShouldBe("&lt;b&gt;bold&lt;&#x2F;b&gt;"); // SparkPost also escapes "/"
        (await Render("{{{note}}}", data)).Html.ShouldBe("<b>bold</b>");
    }

    [Fact]
    public async Task Render_dynamic_content_renders_dynamic_html()
    {
        var data = new Dictionary<string, object>
        {
            ["name"] = "Natalie",
            ["dynamic_html"] = new Dictionary<string, object> { ["greeting"] = "<p>Welcome {{name}}</p>" }
        };

        var result = await Render("{{render_dynamic_content(dynamic_html.greeting)}}", data);

        result.Html.ShouldBe("<p>Welcome Natalie</p>");
    }
}
