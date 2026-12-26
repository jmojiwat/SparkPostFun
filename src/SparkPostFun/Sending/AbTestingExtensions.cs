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
            (envIO, env) => env.Client.Post(($"/api/{env.Version}/ab-test/{EscapePath(id)}/cancel"), new CancelAbTest(), envIO.Token)
                .MapAsync(msg => ToResponse<Unit>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, CreateAbTestResponse>> CreateAbTest(CreateAbTest request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CreateAbTestResponse>>(
            (envIO, env) => env.Client.Post(($"/api/{env.Version}/ab-test"), request, envIO.Token)
                .MapAsync(msg => ToResponse<CreateAbTestResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, CreateAbTestDraftResponse>> CreateAbTestDraft(CreateAbTestDraft request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, CreateAbTestDraftResponse>>(
            (envIO, env) => env.Client.Post(($"/api/{env.Version}/ab-test/draft"), request, envIO.Token)
                .MapAsync(msg => ToResponse<CreateAbTestDraftResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteAbTest(string id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) => env.Client.Delete(($"/api/{env.Version}/ab-test/{EscapePath(id)}"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteAbTestDraft(string id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
            (envIO, env) => env.Client.Delete(($"/api/{env.Version}/ab-test/draft/{EscapePath(id)}"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListAbTestsResponse>> ListAbTests()
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListAbTestsResponse>>(
            (envIO, env) => env.Client.Get<ListAbTestsResponse>(($"/api/{env.Version}/ab-test"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListAbTestsResponse>> ListAbTests(AbTestingStatus status)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListAbTestsResponse>>(
            (envIO, env) => env.Client.Get<ListAbTestsResponse>(($"/api/{env.Version}/ab-test?status={ToApiValue(status)}"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveAbTestResponse>> RetrieveAbTest(string id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveAbTestResponse>>(
            (envIO, env) => env.Client.Get<RetrieveAbTestResponse>(($"/api/{env.Version}/ab-test/{EscapePath(id)}"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveAbTestResponse>> RetrieveAbTest(string id, int version)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveAbTestResponse>>(
            (envIO, env) => env.Client.Get<RetrieveAbTestResponse>(($"/api/{env.Version}/ab-test/{EscapePath(id)}?version={version}"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveAbTestDraftResponse>> RetrieveAbTestDraft(string id)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveAbTestDraftResponse>>(
            (envIO, env) => env.Client.Get<RetrieveAbTestDraftResponse>(($"/api/{env.Version}/ab-test/draft/{EscapePath(id)}"), envIO.Token)
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, ScheduleAbTestDraftResponse>> ScheduleAbTestDraft(string id, ScheduleAbTestDraft request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ScheduleAbTestDraftResponse>>(
            (envIO, env) => env.Client.Post(($"/api/{env.Version}/ab-test/draft/{EscapePath(id)}/schedule"), request, envIO.Token)
                .MapAsync(msg => ToResponse<ScheduleAbTestDraftResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateAbTestResponse>> UpdateAbTest(string id, UpdateAbTest request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateAbTestResponse>>(
            (envIO, env) => env.Client.Put(($"/api/{env.Version}/ab-test/{EscapePath(id)}"), request, envIO.Token)
                .MapAsync(msg => ToResponse<UpdateAbTestResponse>(msg, envIO.Token))
            );
    }

    public static Eff<SparkPostEnvironment, Either<ErrorResponse, UpdateAbTestDraftResponse>> UpdateAbTestDraft(string id, UpdateAbTest request)
    {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, UpdateAbTestDraftResponse>>(
            (envIO, env) => env.Client.Put(($"/api/{env.Version}/ab-test/draft/{EscapePath(id)}"), request, envIO.Token)
                .MapAsync(msg => ToResponse<UpdateAbTestDraftResponse>(msg, envIO.Token))
            );
    }
}