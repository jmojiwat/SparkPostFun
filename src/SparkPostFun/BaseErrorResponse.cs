using System.Net;
using System.Text.Json.Serialization;

namespace SparkPostFun
{
    public abstract record BaseErrorResponse
    {
        [JsonIgnore]
        public HttpStatusCode StatusCode { get; init; }

        /// <summary>
        /// The raw response body, useful when SparkPost (or a proxy) returns a non JSON error.
        /// </summary>
        [JsonIgnore]
        public string? RawContent { get; init; }
    }
}
