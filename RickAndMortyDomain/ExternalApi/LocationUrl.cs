using RickAndMortyDomain.Records;

namespace RickAndMortyDomain.ExternalApi
{
    public class LocationUrl
    {
        public int Id { get; init; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public string? Dimension { get; set; }
        public List<string>? Residents { get; set; }
        public List<CharacterRecord>? Inhabitants { get; set; }
    }
}