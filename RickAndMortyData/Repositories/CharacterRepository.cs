using Microsoft.EntityFrameworkCore;
using RickAndMortyData.Data;
using RickAndMortyData.Interfaces;
using RickAndMortyDomain.Character;

namespace RickAndMortyData.Repositories
{
    public class CharacterRepository(RickAndMortyDBContext rickAndMoryDBContext) : ICharacterRepository
    {
        public async Task<List<CharacterSchema>> GetAllCharacters()
        {
            List<CharacterSchema> characters = await rickAndMoryDBContext.Characters.Include(cha => cha.Location).ToListAsync();
            return characters;
        }
        public Task<CharacterSchema?> GetCharacterById(int id)
        {
            return rickAndMoryDBContext.Characters.AsNoTracking().Include(cha => cha.Location).FirstOrDefaultAsync(x => x.Id == id);
        }
        public Task<CharacterSchema?> GetCharacterByName(string? name)
        {
            return rickAndMoryDBContext.Characters.AsNoTracking().Include(cha => cha.Location).FirstOrDefaultAsync(x => x.Name == name);
        }
        public async Task<CharacterSchema?> DeleteCharacter(int id)
        {
            CharacterSchema? character = await GetCharacterById(id);
            if (character != null)
            {
                rickAndMoryDBContext.Characters.Remove(character);
                await rickAndMoryDBContext.SaveChangesAsync();
            }
            return character;
        }
        public async Task<CharacterSchema> CreateCharacter(CharacterSchema character)
        {
            await rickAndMoryDBContext.Characters.AddAsync(character);
            await rickAndMoryDBContext.SaveChangesAsync();
            return character;
        }
        public async Task<CharacterSchema> UpdateCharacter(CharacterSchema characterNew)
        {
            rickAndMoryDBContext.Characters.Update(characterNew);
            await rickAndMoryDBContext.SaveChangesAsync();
            return characterNew;
        }
    }
}