using LanguageExt;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SparkPostFun.Sending;
using static LanguageExt.Prelude;
using static SparkPostFun.Infrastructure.JsonSerializerOptionsExtensions;

namespace SparkPostFun
{
    public static class ClientExtensions
    {
        private static readonly JsonSerializerOptions ResponseSerializerOptions = DefaultJsonSerializerOptions();

        internal static Uri BuildBaseUri(string host)
        {
            var builder = new UriBuilder("https", host);
            return builder.Uri;
        }

        internal static async Task<Either<ErrorResponse, TResponse>> ToResponse<TResponse>(HttpResponseMessage message, CancellationToken cancellationToken = default)
        {
            using (message)
            {
                var body = await ReadBody(message, cancellationToken).ConfigureAwait(false);

                if (!message.IsSuccessStatusCode)
                {
                    var error = TryDeserialize<ErrorResponse>(body) ?? new ErrorResponse();
                    error = error with { StatusCode = message.StatusCode, RawContent = body };
                    if (error.Errors is not { Count: > 0 })
                    {
                        error = error with
                        {
                            Errors = new List<Error> { new() { Message = message.ReasonPhrase ?? message.StatusCode.ToString() } }
                        };
                    }

                    Trace.TraceError($"SparkPostFun: {(int)message.StatusCode} {body}");
                    return Left(error);
                }

                return ToSuccess<ErrorResponse, TResponse>(message, body,
                    reason => new ErrorResponse
                    {
                        StatusCode = message.StatusCode,
                        RawContent = body,
                        Errors = new List<Error> { new() { Message = reason } }
                    });
            }
        }

        internal static async Task<Either<TError, TResponse>> ToResponse<TError, TResponse>(HttpResponseMessage message, CancellationToken cancellationToken = default)
            where TError : BaseErrorResponse, new()
        {
            using (message)
            {
                var body = await ReadBody(message, cancellationToken).ConfigureAwait(false);

                if (!message.IsSuccessStatusCode)
                {
                    var error = (TryDeserialize<TError>(body) ?? new TError()) with
                    {
                        StatusCode = message.StatusCode,
                        RawContent = body
                    };

                    Trace.TraceError($"SparkPostFun: {(int)message.StatusCode} {body}");
                    return Left(error);
                }

                return ToSuccess<TError, TResponse>(message, body,
                    _ => new TError { StatusCode = message.StatusCode, RawContent = body });
            }
        }

        private static Either<TError, TResponse> ToSuccess<TError, TResponse>(HttpResponseMessage message, string body,
            Func<string, TError> error)
        {
            if (string.IsNullOrWhiteSpace(body))
            {
                // e.g. 204 No Content from DELETE endpoints.
                return typeof(TResponse) == typeof(Unit)
                    ? Right((TResponse)(object)unit)
                    : Left(error($"Empty response body ({(int)message.StatusCode})."));
            }

            if (typeof(TResponse) == typeof(Unit))
            {
                return Right((TResponse)(object)unit);
            }

            try
            {
                var response = JsonSerializer.Deserialize<TResponse>(body, ResponseSerializerOptions);
                return response is null
                    ? Left(error("Response body deserialized to null."))
                    : Right(response);
            }
            catch (JsonException ex)
            {
                Trace.TraceError($"SparkPostFun: unable to deserialize {typeof(TResponse).Name}: {ex.Message}");
                return Left(error($"Unable to deserialize {typeof(TResponse).Name}: {ex.Message}"));
            }
        }

        private static async Task<string> ReadBody(HttpResponseMessage message, CancellationToken cancellationToken) =>
            message.Content is null
                ? string.Empty
                : await message.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

        private static T? TryDeserialize<T>(string body) where T : class
        {
            if (string.IsNullOrWhiteSpace(body)) return null;

            try
            {
                return JsonSerializer.Deserialize<T>(body, ResponseSerializerOptions);
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
