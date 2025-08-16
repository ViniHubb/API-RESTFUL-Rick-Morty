using RickAndMortyDomain.ENUMs.User;

namespace RickAndMortyDomain.DTOs
{
    public class UserDTO
    {
        public int Id { get; init; }
        public string? Name { get; set; }
        public string? Password { get; set; }
        public string? Role { get; set; }
        public string? UserKey { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool Error { get; set; }
        public string? Message { get; set; }
    }
}