using System.Net;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using SparkPostFun.Sending;

namespace SparkPostFun
{
    public record ErrorResponse
    {
        [JsonIgnore]
        public HttpStatusCode StatusCode { get; init; }

        /// <summary>
        /// The raw response body, useful when SparkPost (or a proxy) returns a non JSON error.
        /// </summary>
        [JsonIgnore]
        public string? RawContent { get; init; }

        public IList<Error> Errors { get; init; } = new List<Error>();
    }
}
