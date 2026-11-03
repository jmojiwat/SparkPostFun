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
            env => env.Client.Post(($"/api/{env.Version}/recipient-lists"), request)
                .MapAsync(ToResponse<CreateRecipientListResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, CreateRecipientListResponse>>
        CreateRecipientList(CreateRecipientList request,
            int numberOfRecipientErrors)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CreateRecipientListResponse>>(
            env => env.Client.Post(($"/api/{env.Version}/recipient-lists?num_rcpt_errors={numberOfRecipientErrors}"), request)
                .MapAsync(ToResponse<CreateRecipientListResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteRecipientList(
        string id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            env => env.Client.Delete(($"/api/{env.Version}/recipient-lists/{EscapePath(id)}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListRecipientListsResponse>>
        ListRecipientLists()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListRecipientListsResponse>>(
            env => env.Client.Get<ListRecipientListsResponse>(($"/api/{env.Version}/recipient-lists"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveRecipientListResponse>>
        RetrieveRecipientList(string id, bool showRecipients = false)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveRecipientListResponse>>(
            env => env.Client.Get<RetrieveRecipientListResponse>(($"/api/{env.Version}/recipient-lists/{EscapePath(id)}?show_recipients={ToApiValue(showRecipients)}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateRecipientListResponse>>
        UpdateRecipientList(string id, UpdateRecipientList request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateRecipientListResponse>>(
            env => env.Client.Put(($"/api/{env.Version}/recipient-lists/{EscapePath(id)}"), request)
                .MapAsync(ToResponse<UpdateRecipientListResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateRecipientListResponse>>
        UpdateRecipientList(string id, UpdateRecipientList request, int numberOfRecipientErrors)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateRecipientListResponse>>(
            env => env.Client.Put(($"/api/{env.Version}/recipient-lists/{EscapePath(id)}?num_rcpt_errors={numberOfRecipientErrors}"), request)
                .MapAsync(ToResponse<UpdateRecipientListResponse>)
            );
    }
}