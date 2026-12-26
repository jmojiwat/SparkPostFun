using System.Text.Json.Serialization;

namespace SparkPostFun.Sending
{
    public record CheckTrackingDomainCertificateResponse
    {
        public CheckTrackingDomainCertificateResponseResult Results { get; init; } = new();
    }

    public record CheckTrackingDomainCertificateResponseResult
    {
        public string? Domain { get; init; }

        // SparkPost returns this field in camelCase.
        [JsonPropertyName("supportsManagedCertificate")]
        public bool SupportsManagedCertificate { get; init; }
    }

    public record EnableTrackingDomainCertificateResponse
    {
        public EnableTrackingDomainCertificateResponseResult Results { get; init; } = new();
    }

    public record EnableTrackingDomainCertificateResponseResult
    {
        public string? Message { get; init; }
    }
}
