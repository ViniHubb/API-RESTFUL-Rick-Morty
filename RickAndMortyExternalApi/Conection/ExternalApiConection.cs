using RickAndMortyExternalApi.Interfaces;

namespace RickAndMortyExternalApi.Conection
{
    public class ExternalApiConection(IHttpClientFactory httpFactory) : IExternalApiConection
    {
        public async Task<HttpResponseMessage> GetExternalApi(string url)
        {
            using HttpClient http = httpFactory.CreateClient();
            HttpResponseMessage response = await http.GetAsync(url);

            return response;
        }
    }
}