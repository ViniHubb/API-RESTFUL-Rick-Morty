using RickAndMortyDomain.ExternalApi;

namespace RickAndMortyDomain.ExternalApi
{
    public class ExternalApiCharacterDeserialize
    {
        public Info? Info { get; set; }
        public List<CharacterUrl>? Results { get; set; }
        public bool Error { get; set; } = false;

    }
    public class ExternalApiLocationDeserialize
    {
        public Info? Info { get; set; }
        public List<LocationUrl>? Results { get; set; }
        public bool Error { get; set; } = false;
    }
    public class Info
    {
        public int Count { get; set; }
        public int Pages { get; set; }
        public string? Next { get; set; }
        public string? Prev { get; set; }
    }

}