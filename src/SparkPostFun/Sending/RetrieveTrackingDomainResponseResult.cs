namespace SparkPostFun.Sending
{
    public record RetrieveTrackingDomainResponseResult
    {
        public string? Domain { get; init; }
        public int Port { get; init; }
        public bool Secure { get; init; }
        public bool Default { get; init; }
        public TrackingDomainStatus? Status { get; init; }
        public bool? UsesManagedCertificate { get; init; }
        public TrackingDomainTlsCertificate? TlsCertificate { get; init; }
        public int? SubaccountId { get; init; }
    }
}
