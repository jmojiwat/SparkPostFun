using System;
using System.Collections.Generic;

namespace SparkPostFun.Sending
{
    public record DkimKey
    {
        public string? Id { get; init; }
        public string? SigningDomain { get; init; }
        public string? Public { get; init; }
        public string? Selector { get; init; }
        public string? Headers { get; init; }
        public DkimStatus? DkimStatus { get; init; }
        public bool? IsDefault { get; init; }
        public int? DkimKeyLength { get; init; }
        public DateTimeOffset? CreatedAt { get; init; }
        public DateTimeOffset? UpdatedAt { get; init; }

        /// <summary>
        /// Only returned when retrieving, creating or verifying a single key.
        /// </summary>
        public DkimKeyDns? Dns { get; init; }
    }

    public record DkimKeyDns
    {
        public string? DkimRecord { get; init; }
        public string? DkimValue { get; init; }
        public string? DkimError { get; init; }
    }

    /// <param name="Id">1-64 characters: letters, digits, hyphen and underscore. "default" is reserved.</param>
    public record CreateDkimKey(string Id)
    {
        public string? SigningDomain { get; init; }
        public string? Headers { get; init; }

        /// <summary>Private, Public and Selector must be provided together, otherwise SparkPost generates them.</summary>
        public string? Private { get; init; }
        public string? Public { get; init; }
        public string? Selector { get; init; }
        public int? DkimKeyLength { get; init; }
    }

    public record UpdateDkimKey
    {
        public string? SigningDomain { get; init; }
        public string? Headers { get; init; }

        /// <summary>Private, Public and Selector must be provided together.</summary>
        public string? Private { get; init; }
        public string? Public { get; init; }
        public string? Selector { get; init; }
    }

    public record DkimKeyResponse
    {
        public DkimKey Results { get; init; } = new();
    }

    public record ListDkimKeysResponse
    {
        public IList<DkimKey> Results { get; init; } = new List<DkimKey>();
        public int TotalCount { get; init; }
    }
}
