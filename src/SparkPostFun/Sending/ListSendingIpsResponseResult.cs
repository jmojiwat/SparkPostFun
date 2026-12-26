namespace SparkPostFun.Sending
{
    public record ListSendingIpsResponseResult
    {
        public string? ExternalIp { get; init; }
        public string? Hostname { get; init; }
        public string? IpPool { get; init; }
        public bool CustomerProvided { get; init; }
        public bool AutoWarmupEnabled { get; init; }
        public int AutoWarmupStage { get; init; }
    }
}