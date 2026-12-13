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
            SetAuthorizationHeader(token);
            return await  _httpClient.GetAsync(endpoint);
        }

        public async Task<HttpResponseMessage> PostAsync(
            string endpoint,
            object payload,
            string? token)
        {
            SetAuthorizationHeader(token);
            return await _httpClient.PostAsJsonAsync(endpoint, payload);   
        }

        public async Task<HttpResponseMessage> PutAsync(
            string endpoint,
            object payload,
            string? token)
        {
            SetAuthorizationHeader(token);
            return await _httpClient.PutAsJsonAsync(endpoint, payload);
        }

        public async Task<HttpResponseMessage> DeleteAsync(
            string endpoint,
            string? token)
        {
            SetAuthorizationHeader(token);
            return await _httpClient.DeleteAsync(endpoint);
        }

        private void SetAuthorizationHeader(string? token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;

            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(token);
            }
        }
    }
}