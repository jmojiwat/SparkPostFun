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
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CreateSnippetResponse>>(
            (envIO, env) => env.Client.Post("/api/labs/snippets", request, envIO.Token)
                .MapAsync(msg => ToResponse<CreateSnippetResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteSnippet(string id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) => env.Client.Delete($"/api/labs/snippets/{EscapePath(id)}", envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListSnippetsResponse>> ListSnippets()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListSnippetsResponse>>(
            (envIO, env) => env.Client.Get<ListSnippetsResponse>("/api/labs/snippets", envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveSnippetResponse>> RetrieveSnippet(string id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveSnippetResponse>>(
            (envIO, env) => env.Client.Get<RetrieveSnippetResponse>($"/api/labs/snippets/{EscapePath(id)}", envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> UpdateSnippet(string id, UpdateSnippet request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) => env.Client.Put($"/api/labs/snippets/{EscapePath(id)}", request, envIO.Token)
                .MapAsync(msg => ToResponse<Unit>(msg, envIO.Token))
            );
    }
}