using System.Collections.Generic;

namespace SparkPostFun.Sending
{
    public record UpdateTemplateContent
    {
        public UpdateTemplateContent(SenderAddress from, string subject)
        {
            From = from;
            Subject = subject;
        }

        public UpdateTemplateContent(string from, string subject)
        {
            From = from;
            Subject = subject;
        }

        public object From { get; init; }
        public string Subject { get; init; }
        public string? Html { get; init; }
        public string? Text { get; init; }
        public string? AmpHtml { get; init; }
        public string? ReplyTo { get; init; }
        public IDictionary<string, string>? Headers { get; init; }
    }
}
