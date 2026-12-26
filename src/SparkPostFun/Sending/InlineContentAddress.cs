namespace SparkPostFun.Sending
{
    public record InlineContentAddress
    {
        public string? Email { get; init; }
        public string? Name { get; init; }
    }
}