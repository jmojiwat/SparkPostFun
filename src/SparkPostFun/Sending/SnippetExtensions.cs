using System.Threading.Tasks;
using LanguageExt;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;
using static SparkPostFun.ClientExtensions;
using static LanguageExt.Prelude;

namespace SparkPostFun.Sending;

public static class SnippetExtensions
{
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, CreateSnippetResponse>> CreateSnippet(CreateSnippet request)
    {
        var requestUrl = "/api/labs/snippets";
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CreateSnippetResponse>>(
            env => env.Client.Post(requestUrl, request)
                .MapAsync(ToResponse<CreateSnippetResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteSnippet(string id)
    {
        var requestUrl = $"/api/labs/snippets/{EscapePath(id)}";
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            env => env.Client.Delete(requestUrl)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListSnippetsResponse>> ListSnippets()
    {
        var requestUrl = "/api/labs/snippets";
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListSnippetsResponse>>(
            env => env.Client.Get<ListSnippetsResponse>(requestUrl)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveSnippetResponse>> RetrieveSnippet(string id)
    {
        var requestUrl = $"/api/labs/snippets/{EscapePath(id)}";
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveSnippetResponse>>(
            env => env.Client.Get<RetrieveSnippetResponse>(requestUrl)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> UpdateSnippet(string id, UpdateSnippet request)
    {
        var requestUrl = $"/api/labs/snippets/{EscapePath(id)}";
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            env => env.Client.Put(requestUrl, request)
                .MapAsync(ToResponse<Unit>)
            );
    }
}