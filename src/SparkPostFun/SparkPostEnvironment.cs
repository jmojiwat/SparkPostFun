namespace SparkPostFun;

public record SparkPostEnvironment
{
    public required Client Client { get; init; }
    public required string Version { get; init; }
}
