namespace API_BDD_Acceptance_Test.Core.ApiClient
{
    public interface IApiClient
    {
        Task<HttpResponseMessage> GetAsync(
            string endpoint, 
            string? token = null
        );
        
        Task<HttpResponseMessage> PostAsync(
            string endpoint,
            object payload,
            string? token = null
        );

        Task<HttpResponseMessage> PutAsync(
            string endpoint,
            object payload,
            string? token = null
        );
        
        Task<HttpResponseMessage> DeleteAsync(
            string endpoint,
            string? token = null
        );

    }
}