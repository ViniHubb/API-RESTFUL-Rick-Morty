using RickAndMortyDomain.Records;

namespace RickAndMortyService.Interfaces
{
    public interface ILocationValidator
    {
        public bool IdValidation(int id);
        public bool NameValidation(string? name);
        public string FullValidation(LocationRecord? record);
    }
}