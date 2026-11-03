namespace SparkPostFun.Sending
{
    /// <summary>
    /// Unset values are omitted from the request so SparkPost keeps its current/default setting.
    /// </summary>
    public record TemplateOptions
    {
        public bool? Transactional { get; init; }
        public bool? OpenTracking { get; init; }
        public bool? ClickTracking { get; init; }
    }
}
