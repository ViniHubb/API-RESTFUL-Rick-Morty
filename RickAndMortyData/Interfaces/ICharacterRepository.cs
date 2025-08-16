using RickAndMortyDomain.Character;

namespace RickAndMortyData.Interfaces
{
    public interface ICharacterRepository
    {
        public Task<List<CharacterSchema>> GetAllCharacters();
        public Task<CharacterSchema?> GetCharacterById(int id);
        public Task<CharacterSchema?> GetCharacterByName(string? name);
        public Task<CharacterSchema> CreateCharacter(CharacterSchema character);
        public Task<CharacterSchema?> DeleteCharacter(int id);
        public Task<CharacterSchema> UpdateCharacter(CharacterSchema characterNew);
    }
}
