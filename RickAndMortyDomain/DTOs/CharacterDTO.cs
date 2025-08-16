using RickAndMortyDomain.Records;
using System.Text.Json.Serialization;

namespace RickAndMortyDomain.DTOs
{
    public class CharacterDTO
    {
        public int Id { get; init; }
        public required string Name { get; set; }
        public required string Status { get; set; }
        public required string Species { get; set; }
        public required string Type { get; set; }
        public required string Gender { get; set; }
        public required string Image { get; set; }
        public int? LocationId { get; set; }
        public LocationRecord? Localization { get; set; }
    }
}