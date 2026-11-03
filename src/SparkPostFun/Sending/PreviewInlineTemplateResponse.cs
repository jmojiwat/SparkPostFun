namespace SparkPostFun.Sending
{
    public record PreviewInlineTemplateResponse
    {
        public TemplateContent Results { get; init; } = new();
    }
}
