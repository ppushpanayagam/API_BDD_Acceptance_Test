using System.Net.Http.Headers;

namespace API_BDD_Acceptance_Test.Core.ApiClient
{
    public class HttpApiClient : IApiClient
    {
        private readonly HttpClient  _httpClient;

        public HttpApiClient(HttpClient httpClient)
        {
            _httpClient =  httpClient;
        }

        public async Task<HttpResponseMessage> GetAsync(
            string endpoint,
            string? token)
        {
            using var request = CreateRequest(HttpMethod.Get, endpoint, token);
            return await _httpClient.SendAsync(request);
        }

        public async Task<HttpResponseMessage> PostAsync(
            string endpoint,
            object payload,
            string? token)
        {
            using var request = CreateRequest(HttpMethod.Post, endpoint, token, payload);
            return await _httpClient.SendAsync(request);   
        }

        public async Task<HttpResponseMessage> PutAsync(
            string endpoint,
            object payload,
            string? token)
        {
            using var request = CreateRequest(HttpMethod.Put, endpoint, token, payload);
            return await _httpClient.SendAsync(request);
        }

        public async Task<HttpResponseMessage> DeleteAsync(
            string endpoint,
            string? token)
        {
            using var request = CreateRequest(HttpMethod.Delete, endpoint, token);
            return await _httpClient.SendAsync(request);
        }

        private HttpRequestMessage CreateRequest(
                HttpMethod method,
                string endpoint,
                string? token,
                object? payload = null
            )
        {
            var request = new HttpRequestMessage(method, endpoint);
            if (payload != null)
            {
                request.Content = JsonContent.Create(payload);
            }

            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            
            return request;
        }
    }
}