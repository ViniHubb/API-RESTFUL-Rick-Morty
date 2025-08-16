using RickAndMortyDomain.Records;

namespace RickAndMortyDomain.ExternalApi
{
    public class CharacterUrl
    {
        public int Id { get; init; }
        public string? Name { get; set; }
        public string? Status { get; set; }
        public string? Species { get; set; }
        public string? Type { get; set; }
        public string? Gender { get; set; }
        public string? Image { get; set; }
        public Location? location { get; set; }
        public int? LocationId { get; set; }
        public LocationRecord? Localization { get; set; }
    }
    public class Location
    {
        public string? Url { get; set; }
    }
}