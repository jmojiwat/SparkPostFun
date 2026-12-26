using System.Threading.Tasks;
using LanguageExt;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;
using static SparkPostFun.ClientExtensions;
using static LanguageExt.Prelude;

namespace SparkPostFun.Sending;

public static class RecipientListExtensions
{
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, CreateRecipientListResponse>>
        CreateRecipientList(CreateRecipientList request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CreateRecipientListResponse>>(
            (envIO, env) => env.Client.Post(($"/api/{env.Version}/recipient-lists"), request, envIO.Token)
                .MapAsync(msg => ToResponse<CreateRecipientListResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, CreateRecipientListResponse>>
        CreateRecipientList(CreateRecipientList request,
            int numberOfRecipientErrors)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CreateRecipientListResponse>>(
            (envIO, env) => env.Client.Post(($"/api/{env.Version}/recipient-lists?num_rcpt_errors={numberOfRecipientErrors}"), request, envIO.Token)
                .MapAsync(msg => ToResponse<CreateRecipientListResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteRecipientList(
        string id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) => env.Client.Delete(($"/api/{env.Version}/recipient-lists/{EscapePath(id)}"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListRecipientListsResponse>>
        ListRecipientLists()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListRecipientListsResponse>>(
            (envIO, env) => env.Client.Get<ListRecipientListsResponse>(($"/api/{env.Version}/recipient-lists"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveRecipientListResponse>>
        RetrieveRecipientList(string id, bool showRecipients = false)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveRecipientListResponse>>(
            (envIO, env) => env.Client.Get<RetrieveRecipientListResponse>(($"/api/{env.Version}/recipient-lists/{EscapePath(id)}?show_recipients={ToApiValue(showRecipients)}"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateRecipientListResponse>>
        UpdateRecipientList(string id, UpdateRecipientList request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateRecipientListResponse>>(
            (envIO, env) => env.Client.Put(($"/api/{env.Version}/recipient-lists/{EscapePath(id)}"), request, envIO.Token)
                .MapAsync(msg => ToResponse<UpdateRecipientListResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateRecipientListResponse>>
        UpdateRecipientList(string id, UpdateRecipientList request, int numberOfRecipientErrors)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateRecipientListResponse>>(
            (envIO, env) => env.Client.Put(($"/api/{env.Version}/recipient-lists/{EscapePath(id)}?num_rcpt_errors={numberOfRecipientErrors}"), request, envIO.Token)
                .MapAsync(msg => ToResponse<UpdateRecipientListResponse>(msg, envIO.Token))
            );
    }
}