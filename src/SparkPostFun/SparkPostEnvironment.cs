namespace SparkPostFun;

public record SparkPostEnvironment
{
    public Client Client { get; init; }
    public string Version { get; init; }
}
