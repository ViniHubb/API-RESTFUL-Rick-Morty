using RickAndMortyDomain.DTOs;

namespace RickAndMortyService.Interfaces
{
    public interface IAllServices
    {
        public Task<CharacterResponseDTO> GetCharacterByName(string? name);
        public Task<LocationResponseDTO> GetLocationByName(string? name);
    }
}
