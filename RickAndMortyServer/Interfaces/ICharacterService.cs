using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.ExternalApi;
using RickAndMortyDomain.Records;

namespace RickAndMortyService.Interfaces
{
    public interface ICharacterService
    {
        public Task<CharacterResponseDTO> GetAllCharacters();
        public Task<CharacterResponseDTO> GetCharacterById(int id);
        public Task<CharacterResponseDTO> CreateCharacter(CharacterRecord? characterNew);
        public Task<CharacterResponseDTO> DeleteCharacter(int id);
        public Task<CharacterResponseDTO> UpdateCharacter(CharacterRecord characterNew);
    }
}
