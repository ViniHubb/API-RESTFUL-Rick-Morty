using RickAndMortyDomain.Records;
using System.Text.Json.Serialization;

namespace RickAndMortyDomain.DTOs
{
    public class LocationDTO
    {
        public int Id { get; init; }
        public required string Name { get; set; }
        public required string Type { get; set; }
        public required string Dimension { get; set; }
        public List<CharacterRecord>? Inhabitants { get; set; }
    }
}