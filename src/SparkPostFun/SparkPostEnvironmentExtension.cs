using System.Net.Http;

namespace SparkPostFun;

public static class SparkPostEnvironmentExtension
{
    public static SparkPostEnvironment InitializeEnvironment(HttpClient httpClient, string apiKey, string host = Hosts.Host,
        string version = "v1")
    {
        var client = new Client(httpClient, apiKey, host, version);

        return new SparkPostEnvironment
        {
            Client = client,
            Version = version
        };
    }

    /// <summary>
    /// Returns an environment whose requests are sent on behalf of the subaccount (X-MSYS-SUBACCOUNT header).
    /// </summary>
    public static SparkPostEnvironment WithSubaccount(this SparkPostEnvironment env, int subaccountId) =>
        env with { Client = env.Client.WithSubaccount(subaccountId) };

    /// <summary>
    /// Returns an environment whose requests are sent as the primary account (no subaccount header).
    /// </summary>
    public static SparkPostEnvironment WithPrimaryAccount(this SparkPostEnvironment env) =>
        env with { Client = env.Client.WithPrimaryAccount() };
}
