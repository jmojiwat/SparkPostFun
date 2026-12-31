using System.Text.Json.Serialization;
using SparkPostFun.Infrastructure;

namespace SparkPostFun.Analytics
{
    public record CreateWebhookError
    {
        [JsonConverter(typeof(ErrorCodeConverter))]
        public string? Code { get; init; }
        public string? Message { get; init; }
        public WebhookErrorResponse? Response { get; init; }
    }
}