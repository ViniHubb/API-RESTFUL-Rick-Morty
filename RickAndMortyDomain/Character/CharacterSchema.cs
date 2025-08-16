using RickAndMortyDomain.ENUMs.Character;
using RickAndMortyDomain.Location;

namespace RickAndMortyDomain.Character
{
    public class CharacterSchema
    {
        public int Id { get; init; }
        public required string Name { get; set; }
        public EnumStatus Status { get; set; }
        public required string Species { get; set; }
        public required string Type { get; set; }
        public EnumGenders Gender { get; set; }
        public required string Image { get; set; }
        public int? LocationId { get; set; }
        public LocationSchema? Location { get; set; }
    }
}
