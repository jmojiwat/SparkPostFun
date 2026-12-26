using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using LanguageExt;
using static LanguageExt.Prelude;
using static SparkPostFun.Infrastructure.JsonSerializerOptionsExtensions;
using static SparkPostFun.ClientExtensions;

namespace SparkPostFun
{
    public class Client : IDisposable
    {
        internal const string SubaccountHeader = "X-MSYS-SUBACCOUNT";

        private readonly HttpClient httpClient;
        private readonly bool ownsHttpClient;
        public string ApiKey { get; }
        public string Host { get; }
        public string Version { get; }

        /// <summary>
        /// When set, every request is sent with the X-MSYS-SUBACCOUNT header.
        /// </summary>
        public Option<int> SubaccountId { get; }

        private static readonly JsonSerializerOptions JsonSerializerOptions1 = DefaultJsonSerializerOptions();

        public Client(HttpClient httpClient, string apiKey, string host = Hosts.Host, string version = "v1")
        {
            this.httpClient = httpClient;
            InitializeHttpClient(this.httpClient, apiKey, host);
            ownsHttpClient = true;
            ApiKey = apiKey;
            Host = host;
            Version = version;
        }

        private Client(Client parent, Option<int> subaccountId)
        {
            httpClient = parent.httpClient;
            ownsHttpClient = false;
            ApiKey = parent.ApiKey;
            Host = parent.Host;
            Version = parent.Version;
            SubaccountId = subaccountId;
        }

        /// <summary>
        /// Returns a client that shares the same HttpClient but sends requests on behalf of a subaccount.
        /// Disposing the returned client does not dispose the shared HttpClient.
        /// </summary>
        public Client WithSubaccount(int subaccountId) => new(this, Some(subaccountId));

        /// <summary>
        /// Returns a client that shares the same HttpClient and sends requests as the primary account (no subaccount header).
        /// </summary>
        public Client WithPrimaryAccount() => new(this, None);

        private static void InitializeHttpClient(HttpClient httpClient, string apiKey, string host)
        {
            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            httpClient.DefaultRequestHeaders.Remove("User-Agent");
            httpClient.DefaultRequestHeaders.Add("User-Agent", "SparkPostFun");
            httpClient.BaseAddress = BuildBaseUri(host);
            httpClient.DefaultRequestHeaders.Remove("Authorization");
            httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", apiKey);
        }

        private Task<HttpResponseMessage> Send(HttpMethod method, string requestUri, HttpContent? content, Option<int> subaccountId, CancellationToken cancellationToken)
        {
            var request = new HttpRequestMessage(method, new Uri(requestUri, UriKind.Relative))
            {
                Content = content
            };

            (subaccountId | SubaccountId).Iter(id =>
                request.Headers.Add(SubaccountHeader, id.ToString(CultureInfo.InvariantCulture)));

            return SendAndDispose(request, cancellationToken);
        }

        private async Task<HttpResponseMessage> SendAndDispose(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            using (request)
            {
                return await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
            }
        }

        private static HttpContent ToJsonContent<TRequest>(TRequest request) =>
            JsonContent.Create(request, options: JsonSerializerOptions1);

        public Task<HttpResponseMessage> Post<TRequest>(string requestUri, TRequest request, CancellationToken cancellationToken = default) =>
            Send(HttpMethod.Post, requestUri, ToJsonContent(request), None, cancellationToken);

        public Task<HttpResponseMessage> Post(string requestUri, CancellationToken cancellationToken = default) =>
            Send(HttpMethod.Post, requestUri, null, None, cancellationToken);

        public Task<HttpResponseMessage> Put<TRequest>(string requestUri, TRequest request, CancellationToken cancellationToken = default) =>
            Send(HttpMethod.Put, requestUri, ToJsonContent(request), None, cancellationToken);

        public Task<HttpResponseMessage> PutWithSubaccount<TRequest>(string requestUri, TRequest request, int subaccountId, CancellationToken cancellationToken = default) =>
            Send(HttpMethod.Put, requestUri, ToJsonContent(request), Some(subaccountId), cancellationToken);

        public async Task<Either<ErrorResponse, TResponse>> Get<TResponse>(string requestUri, CancellationToken cancellationToken = default)
        {
            var message = await Send(HttpMethod.Get, requestUri, null, None, cancellationToken).ConfigureAwait(false);
            return await ToResponse<TResponse>(message, cancellationToken).ConfigureAwait(false);
        }

        public async Task<Either<ErrorResponse, TResponse>> GetWithSubaccount<TResponse>(string requestUri, int subaccountId, CancellationToken cancellationToken = default)
        {
            var message = await Send(HttpMethod.Get, requestUri, null, Some(subaccountId), cancellationToken).ConfigureAwait(false);
            return await ToResponse<TResponse>(message, cancellationToken).ConfigureAwait(false);
        }

        public async Task<Either<TError, TResponse>> Get<TError, TResponse>(string requestUri, CancellationToken cancellationToken = default) where TError : BaseErrorResponse, new()
        {
            var message = await Send(HttpMethod.Get, requestUri, null, None, cancellationToken).ConfigureAwait(false);
            return await ToResponse<TError, TResponse>(message, cancellationToken).ConfigureAwait(false);
        }

        public async Task<Either<ErrorResponse, Unit>> Delete(string requestUri, CancellationToken cancellationToken = default)
        {
            var message = await Send(HttpMethod.Delete, requestUri, null, None, cancellationToken).ConfigureAwait(false);
            return await ToResponse<Unit>(message, cancellationToken).ConfigureAwait(false);
        }

        public async Task<Either<ErrorResponse, Unit>> Delete<TRequest>(string requestUri, TRequest request, CancellationToken cancellationToken = default)
        {
            var message = await Send(HttpMethod.Delete, requestUri, ToJsonContent(request), None, cancellationToken).ConfigureAwait(false);
            return await ToResponse<Unit>(message, cancellationToken).ConfigureAwait(false);
        }

        public void Dispose()
        {
            if (ownsHttpClient)
            {
                httpClient.Dispose();
            }
        }
    }
}
