using RickAndMortyDomain.ENUMs.User;

namespace RickAndMortyDomain.Records
{
    public class UserRecord
    {
        public int Id { get; init; }
        public required string Name { get; set; }
        public required string Password { get; set; }
        public string? UserRole { get; set; }
        public string? UserKey { get; set; }
        public DateTime ExpirationDate { get; set; }
    }
}