using System;

namespace SparkPostFun.Sending
{
    public record Suppression
    {
        public string? Recipient { get; init; }

        public SuppressionType Type { get; init; }

        public SuppressionSource Source { get; init; }

        public string? Description { get; init; }

        public DateTimeOffset Created { get; init; }

        public DateTimeOffset Updated { get; init; }

        public int? SubaccountId { get; init; }
    }
}