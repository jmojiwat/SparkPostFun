namespace SparkPostFun.Receiving
{
    public record RelayWebhookBatchItem
    {
        public RelayWebhookMsys? Msys { get; init; }
    }

    public record RelayWebhookMsys
    {
        public RelayWebhookPayload? RelayMessage { get; init; }
    }
}
