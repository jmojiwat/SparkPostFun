using System.Collections.Generic;
using System.Threading.Tasks;
using Shouldly.LanguageExt;
using SparkPostFun.Sending;
using Xunit;
using LanguageExt;

namespace SparkPostFun.Tests.TestCase;

[Trait("Category", "Live")]
public class InlineTest(TestCaseEmailsFixture fixture) : IClassFixture<TestCaseEmailsFixture>
{
    [Fact]
    public async Task Inline_returns_expected_result()
    {
        var address = new Address(fixture.ToAddress);
        var recipients = new List<Recipient>
        {
            new(address)
            {
                SubstitutionData = new Dictionary<string, object>
                {
                    ["firstName"] = "Jane"
                }
            }
        };
        
        var senderAddress = new SenderAddress(fixture.FromAddress);
        var content = new InlineContent(senderAddress, "SparkPost online content example")
        {
            Text = "Greetings {{firstName or 'recipient'}}\nHello from C# land.",
            Html = "<html><body><h2>Greetings {{firstName or 'recipient'}}</h2><p>Hello from C# land.</p></body></html>"
        };
        
        var substitutionData = new Dictionary<string, object>
        {
            ["firstName"] = "Oh Ye Of Little Name"
        };
            
        var transmission = TransmissionExtensions.CreateTransmissionRequest(recipients, content)
            .WithSubstitutionData(substitutionData);
            
        var response = await TransmissionExtensions.CreateTransmission(transmission).RunUnsafeAsync(fixture.SparkPostEnvironment);

        response.ShouldBeRight();
    }
}