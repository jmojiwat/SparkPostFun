using System.Text.Json.Serialization;

namespace SparkPostFun.Sending
{
    /// <summary>
    /// SparkPost uses title case names with spaces for suppression sources, both in responses and in the "sources" filter.
    /// </summary>
    public enum SuppressionSource
    {
        [JsonStringEnumMemberName("Spam Complaint")] SpamComplaint,
        [JsonStringEnumMemberName("List Unsubscribe")] ListUnsubscribe,
        [JsonStringEnumMemberName("Bounce Rule")] BounceRule,
        [JsonStringEnumMemberName("Unsubscribe Link")] UnsubscribeLink,
        [JsonStringEnumMemberName("Manually Added")] ManuallyAdded,
        [JsonStringEnumMemberName("Compliance")] Compliance
    }
}
