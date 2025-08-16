namespace RickAndMortyDomain.DTOs
{
    public class CharacterResponseDTO
    {
        public List<CharacterDTO> CharacterDTOs { get; set; } = [];
        public bool Error { get; set; }
        public string? Message { get; set; }
    }
    public class LocationResponseDTO
    {
        public List<LocationDTO> LocationDTOs { get; set; } = [];
        public bool Error { get; set; }
        public string? Message { get; set; }
    }
}
