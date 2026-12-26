using System;

namespace SparkPostFun.Sending
{
    public record TrackingDomainTlsCertificate
    {
        public DateTimeOffset? IssuedAt { get; init; }
        public DateTimeOffset? ExpiresAt { get; init; }
        public string? ErrorCode { get; init; }
    }
}
