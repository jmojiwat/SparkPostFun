namespace SparkPostFun.Sending
{
    public record TrackingDomainStatus
    {
        public bool Verified { get; init; }
        public CnameStatus CnameStatus { get; init; }
        public ComplianceStatus ComplianceStatus { get; init; }

        /// <summary>
        /// Status of the managed TLS certificate, e.g. "pending" or "valid". Only present when a managed certificate is used.
        /// </summary>
        public string? TlsStatus { get; init; }
    }
}
