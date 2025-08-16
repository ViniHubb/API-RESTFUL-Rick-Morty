using RickAndMortyDomain.Records;

namespace RickAndMortyService.Interfaces
{
    public interface IUserValidator
    {
        public bool IdValidation(int id);
        public bool NameValidation(string? name);
        public string FullValidation(UserRecord? record);
    }
}
