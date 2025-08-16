using RickAndMortyDomain.Records;

namespace RickAndMortyService.Interfaces
{
    public interface ICharacterValidator
    {
        public bool IdValidation(int id);
        public bool NameValidation(string? name);
        public string FullValidation(CharacterRecord? record);
    }
}
