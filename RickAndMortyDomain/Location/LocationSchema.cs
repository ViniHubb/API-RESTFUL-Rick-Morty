using RickAndMortyDomain.Character;

namespace RickAndMortyDomain.Location
{
    public class LocationSchema
    {
        public int Id { get; init; }
        public required string Name { get; set; }
        public required string Type { get; set; }
        public required string Dimension { get; set; }
        public List<CharacterSchema>? Residents { get; set; }
    }
}
