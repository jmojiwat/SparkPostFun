using System.Collections.Generic;
using System.Threading.Tasks;
using Shouldly.LanguageExt;
using SparkPostFun.Sending;
using Xunit;
using LanguageExt;

namespace SparkPostFun.Tests.TestCase
{
    [Trait("Category", "Live")]
    public class CcTest(TestCaseEmailsFixture fixture) : IClassFixture<TestCaseEmailsFixture>
    {
        [Fact]
        public async Task Cc_returns_expected_result()
        {
            var recipients = new List<Recipient>
            {
                new(new Address(fixture.ToAddress)),
                new(new Address(fixture.CcAddress))
                {
                    Type = RecipientType.Cc
                }
            };
            var senderAddress = new SenderAddress(fixture.FromAddress);
            var subject = "SparkPost CC example";
            var content = new InlineContent(senderAddress, subject)
            {
                Text = "This message was sent To 1 recipient, 1 recipient was CC'd."
            };
            
            var transmission = TransmissionExtensions.CreateTransmissionRequest(recipients, content);
            
            var response = await TransmissionExtensions.CreateTransmission(transmission).RunUnsafeAsync(fixture.SparkPostEnvironment);

            response.ShouldBeRight();
        }
    }
}