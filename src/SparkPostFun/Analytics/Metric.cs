using System.Text.Json.Serialization;

namespace SparkPostFun.Analytics
{
    public enum Metric
    {
        CountInjected,
        CountBounce,
        CountRejected,
        CountDelivered,
        [JsonStringEnumMemberName("count_delivered_first")]
        CountDelieveredFirst,
        CountDeliveredSubsequent,
        TotalDeliveryTimeFirst,
        TotalDeliveryTimeSubsequent,
        [JsonStringEnumMemberName("total_msg_volume")]
        TotalMessageVolume,
        CountPolicyRejection,
        CountGenerationRejection,
        CountGenerationFailed,
        CountInbandBounce,
        CountOutofbandBounce,
        CountSoftBounce,
        CountHardBounce,
        CountBlockBounce,
        CountAdminBounce,
        CountUndeterminedBounce,
        CountDelayed,
        CountDelayedFirst,
        CountRendered,
        CountUniqueRendered,
        CountUniqueConfirmedOpened,
        CountClicked,
        CountUniqueClicked,
        CountTargeted,
        CountSent,
        CountAccepted,
        CountSpamComplaint,
        CountInboxPanel,
        CountSpamPanel,
        CountInboxSeed,
        CountSpamSeed,
        CountMovedToInbox,
        CountMovedToSpam,
    }
}