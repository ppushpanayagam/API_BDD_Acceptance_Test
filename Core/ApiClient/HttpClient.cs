using System.Net.Http.Json;

namespace DefaultNamespace
{
    public class HttpApiClient : IApiClient
    {
        private readonly HttpClient  _httpClient;

        public HttpApiClient(HttpClient httpClient)
        {
            _httpClient =  httpClient;
        }

        public async Task<HttpResponseMessage> GetAsync(string endpoint)
        {
            return await  _httpClient.GetAsync(endpoint);
        }

        public async Task<HttpResponseMessage> PostAsync(string endpoint, object payload)
        {
            return await _httpClient.PostAsJsonAsync(endpoint, payload);   
        }

        public async Task<HttpResponseMessage> PutAsync(string endpoint, object payload)
        {
            return await _httpClient.PutAsJsonAsync(endpoint, payload);
        }

        public async Task<HttpResponseMessage> DeleteAsync(string endpoint)
        {
            return await _httpClient.DeleteAsync(endpoint);
        }
    }
}