using RickAndMortyDomain.DTOs;

namespace RickAndMortyDomain.ExternalApi
{
    public class ExternalApiCharacterResponse
    {
        public Info? Info { get; set; }
        public List<CharacterDTO>? Results { get; set; }
        public bool Error { get; set; } = false;

    }
    public class ExternalApiLocationResponse
    {
        public Info? Info { get; set; }
        public List<LocationDTO>? Results { get; set; }
        public bool Error { get; set; } = false;
    }
}
