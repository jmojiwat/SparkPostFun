using System.Threading.Tasks;
using LanguageExt;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;
using static SparkPostFun.ClientExtensions;
using static LanguageExt.Prelude;

namespace SparkPostFun.Sending;

public static class AbTestingExtensions
{
    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> CancelAbTest(string id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            env => env.Client.Post(($"/api/{env.Version}/ab-test/{EscapePath(id)}/cancel"), new CancelAbTest())
                .MapAsync(ToResponse<Unit>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, CreateAbTestResponse>> CreateAbTest(CreateAbTest request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CreateAbTestResponse>>(
            env => env.Client.Post(($"/api/{env.Version}/ab-test"), request)
                .MapAsync(ToResponse<CreateAbTestResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, CreateAbTestDraftResponse>> CreateAbTestDraft(CreateAbTestDraft request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CreateAbTestDraftResponse>>(
            env => env.Client.Post(($"/api/{env.Version}/ab-test/draft"), request)
                .MapAsync(ToResponse<CreateAbTestDraftResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteAbTest(string id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            env => env.Client.Delete(($"/api/{env.Version}/ab-test/{EscapePath(id)}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteAbTestDraft(string id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            env => env.Client.Delete(($"/api/{env.Version}/ab-test/draft/{EscapePath(id)}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListAbTestsResponse>> ListAbTests()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListAbTestsResponse>>(
            env => env.Client.Get<ListAbTestsResponse>(($"/api/{env.Version}/ab-test"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListAbTestsResponse>> ListAbTests(AbTestingStatus status)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListAbTestsResponse>>(
            env => env.Client.Get<ListAbTestsResponse>(($"/api/{env.Version}/ab-test?status={ToApiValue(status)}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveAbTestResponse>> RetrieveAbTest(string id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveAbTestResponse>>(
            env => env.Client.Get<RetrieveAbTestResponse>(($"/api/{env.Version}/ab-test/{EscapePath(id)}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveAbTestResponse>> RetrieveAbTest(string id, int version)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveAbTestResponse>>(
            env => env.Client.Get<RetrieveAbTestResponse>(($"/api/{env.Version}/ab-test/{EscapePath(id)}?version={version}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveAbTestDraftResponse>> RetrieveAbTestDraft(string id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveAbTestDraftResponse>>(
            env => env.Client.Get<RetrieveAbTestDraftResponse>(($"/api/{env.Version}/ab-test/draft/{EscapePath(id)}"))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ScheduleAbTestDraftResponse>> ScheduleAbTestDraft(string id, ScheduleAbTestDraft request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ScheduleAbTestDraftResponse>>(
            env => env.Client.Post(($"/api/{env.Version}/ab-test/draft/{EscapePath(id)}/schedule"), request)
                .MapAsync(ToResponse<ScheduleAbTestDraftResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateAbTestResponse>> UpdateAbTest(string id, UpdateAbTest request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateAbTestResponse>>(
            env => env.Client.Put(($"/api/{env.Version}/ab-test/{EscapePath(id)}"), request)
                .MapAsync(ToResponse<UpdateAbTestResponse>)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateAbTestDraftResponse>> UpdateAbTestDraft(string id, UpdateAbTest request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateAbTestDraftResponse>>(
            env => env.Client.Put(($"/api/{env.Version}/ab-test/draft/{EscapePath(id)}"), request)
                .MapAsync(ToResponse<UpdateAbTestDraftResponse>)
            );
    }
}