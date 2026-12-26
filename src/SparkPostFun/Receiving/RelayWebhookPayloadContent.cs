using System.Collections.Generic;

namespace SparkPostFun.Receiving
{
    public record RelayWebhookPayloadContent
    {
        public string? Html { get; init; }
        public string? Text { get; init; }
        public string? Subject { get; init; }
        public IList<string>? To { get; init; }
        public IList<string>? Cc { get; init; }
        public IList<IDictionary<string, string>>? Headers { get; init; }
        public string? EmailRfc822 { get; init; }
        public bool EmailRfc822IsBase64 { get; init; }
    }
}