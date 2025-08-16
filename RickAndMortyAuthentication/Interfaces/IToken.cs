using RickAndMortyDomain.User;

namespace RickAndMortyAuthentication.Interfaces
{
    public interface IToken
    {
        public string GenerateToken(UserSchema user);
    }
}
