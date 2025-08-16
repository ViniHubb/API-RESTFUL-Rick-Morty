namespace RickAndMortyExternalApi.Interfaces
{
    public interface IExternalApiConection
    {
        public Task<HttpResponseMessage> GetExternalApi(string url);
    }
}
