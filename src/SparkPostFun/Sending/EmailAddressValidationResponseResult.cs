namespace SparkPostFun.Sending
{
    public record EmailAddressValidationResponseResult
    {
        public bool Valid { get; init; }
        public RecipientValidationResult? Result { get; init; }
        public int DeliveryConfidence { get; init; }
        /// <summary>Free text from SparkPost, e.g. "Invalid Domain" or "Mailbox Does Not Exist".</summary>
        public string? Reason { get; init; }
        public bool IsRole { get; init; }
        public bool IsDisposable { get; init; }
        public bool IsFree { get; init; }
        public string? DidYouMean { get; init; }
    }
}