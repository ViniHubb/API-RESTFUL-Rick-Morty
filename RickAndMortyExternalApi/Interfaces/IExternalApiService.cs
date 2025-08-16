using RickAndMortyDomain.ExternalApi;


namespace RickAndMortyExternalApi.Interfaces
{
    public interface IExternalApiService
    {
        public Task<ExternalApiCharacterResponse> GetCharacter(string? name, int page, bool expand);
        public Task<ExternalApiLocationResponse> GetLocation(string? name, int page, bool expand);
    }
}