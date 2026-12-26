using System;
using System.Text.Json.Serialization;

namespace SparkPostFun.Sending
{
    public record ListTemplatesResponseResult
    {
        public string? Id { get; init; }
        public string? Name { get; init; }
        public bool Published { get; init; }
        public string? Description { get; init; }
        public bool HasDraft { get; init; }
        public bool HasPublished { get; init; }
        public DateTimeOffset? LastUse { get; init; }
        public DateTimeOffset? LastUpdateTime { get; init; }
        public bool SharedWithSubaccounts { get; init; }

        /// <summary>
        /// The SparkPost list example spells this field in the singular ("shared_with_subaccount") while
        /// retrieve uses the plural, so both are accepted and mapped to <see cref="SharedWithSubaccounts"/>.
        /// </summary>
        [JsonPropertyName("shared_with_subaccount")]
        [JsonInclude]
        public bool SharedWithSubaccount
        {
            private get => SharedWithSubaccounts;
            init => SharedWithSubaccounts = value;
        }

        public int? SubaccountId { get; init; }
    }
}