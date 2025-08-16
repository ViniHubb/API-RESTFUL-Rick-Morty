using RickAndMortyDomain.ExternalApi;

namespace RickAndMortyCache.Interfaces
{
    public interface ILocationCache
    {
        public Task<bool> AlreadyExistLocation(string name);
        public Task<ExternalApiLocationDeserialize> Earth();
    }
}
