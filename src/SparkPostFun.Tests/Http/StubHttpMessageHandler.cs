using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using LanguageExt;

namespace SparkPostFun.Tests.Http;

/// <summary>
/// A captured request. The body is read eagerly because the client disposes the request after sending.
/// </summary>
public record CapturedRequest(HttpMethod Method, Uri Uri, IDictionary<string, string> Headers, string? ContentType, string? Body)
{
    public string PathAndQuery => Uri.PathAndQuery;
}

/// <summary>
/// Records outgoing requests and returns a canned response, so request building and response handling
/// can be tested without calling SparkPost.
/// </summary>
public sealed class StubHttpMessageHandler(HttpStatusCode statusCode = HttpStatusCode.OK, string? body = "{}", string mediaType = "application/json")
    : HttpMessageHandler
{
    public List<CapturedRequest> Requests { get; } = new();

    public CapturedRequest LastRequest => Requests[^1];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in request.Headers)
        {
            headers[header.Key] = string.Join(",", header.Value);
        }

        var requestBody = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        var contentType = request.Content?.Headers.ContentType?.MediaType;

        Requests.Add(new CapturedRequest(request.Method, request.RequestUri!, headers, contentType, requestBody));

        var response = new HttpResponseMessage(statusCode) { RequestMessage = request };
        if (body is not null)
        {
            response.Content = new StringContent(body, Encoding.UTF8, mediaType);
        }

        return response;
    }
}

public static class Stub
{
    public static (SparkPostEnvironment Env, StubHttpMessageHandler Handler) Environment(
        HttpStatusCode statusCode = HttpStatusCode.OK, string? body = "{}", string mediaType = "application/json")
    {
        var handler = new StubHttpMessageHandler(statusCode, body, mediaType);
        var env = SparkPostEnvironmentExtension.InitializeEnvironment(new HttpClient(handler), "test-api-key");
        return (env, handler);
    }

    public static TRight RightValue<TLeft, TRight>(this Either<TLeft, TRight> either) =>
        either.Match(Right: r => r, Left: l => throw new InvalidOperationException($"Expected Right but was Left: {l}"));

    public static TLeft LeftValue<TLeft, TRight>(this Either<TLeft, TRight> either) =>
        either.Match(Right: r => throw new InvalidOperationException($"Expected Left but was Right: {r}"), Left: l => l);
}
