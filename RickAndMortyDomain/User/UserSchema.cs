using RickAndMortyDomain.ENUMs.User;

namespace RickAndMortyDomain.User
{
    public class UserSchema
    {
        public int Id { get; init; }
        public required string Name { get; set; }
        public required string Password { get; set; }
        public EnumRole Role { get; set; } 
        public string? UserKey { get; set; }
        public DateTime ExpirationDate { get; set; }
    }
}