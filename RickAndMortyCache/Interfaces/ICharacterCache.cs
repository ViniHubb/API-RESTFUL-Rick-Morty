using RickAndMortyDomain.ExternalApi;

namespace RickAndMortyCache.Interfaces
{
    public interface ICharacterCache
    {
        public Task<bool> AlreadyExistCharacter(string name);
        public Task<ExternalApiCharacterDeserialize> Ricks();
    }
}
