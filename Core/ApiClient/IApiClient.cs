namespace DefaultNamespace
{
    public interface IApiClient
    {
        Task<HttpResponseMessage> GetAsync(string endpoint);
        
        Task<HttpResponseMessage> PostAsync(
            string endpoint,
            object payload
        );

        Task<HttpResponseMessage> PutAsync(
            string endpoint,
            object payload
        );
        
        Task<HttpResponseMessage> DeleteAsync(string endpoint);

    }
}