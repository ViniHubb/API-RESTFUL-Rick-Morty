namespace RickAndMortyDomain.Records
{
    public record CharacterRecord
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Status { get; set; }
        public string? Species { get; set; }
        public string? Type { get; set; }
        public string? Gender { get; set; }
        public string? Image { get; set; }
        public int? LocationId { get; set; }
    }
}