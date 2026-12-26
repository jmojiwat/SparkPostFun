using System.Collections.Generic;
using System.Threading.Tasks;
using Shouldly.LanguageExt;
using SparkPostFun.Sending;
using Xunit;
using LanguageExt;

namespace SparkPostFun.Tests.TestCase;

[Trait("Category", "Live")]
public class BccTest(TestCaseEmailsFixture fixture) : IClassFixture<TestCaseEmailsFixture>
{
    [Fact]
    public async Task Bcc_returns_expected_result()
    {
        var recipients = new List<Recipient>
        {
            new(new Address(fixture.ToAddress)),
            new(new Address(fixture.CcAddress))
            {
                Type = RecipientType.Cc
            },
            new(new Address(fixture.BccAddress))
            {
                Type = RecipientType.Bcc
            }
        };
        
        var senderAddress = new SenderAddress(fixture.FromAddress);
        const string subject = "SparkPost BCC / CC example";
        var content = new InlineContent(senderAddress, subject)
        {
            Text = "This message was sent To 1 recipient, 1 recipient was CC'd and 1 sneaky recipient was BCC'd."
        };
            
        var transmission = TransmissionExtensions.CreateTransmissionRequest(recipients, content);
            
        var response = await TransmissionExtensions.CreateTransmission(transmission).RunUnsafeAsync(fixture.SparkPostEnvironment);

        response.ShouldBeRight();
    }
}