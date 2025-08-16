using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RickAndMortyAuthentication.Interfaces;
using RickAndMortyAuthentication.Settings;
using RickAndMortyDomain.User;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RickAndMortyAuthentication.Tokens
{
    public class Token(IOptionsMonitor<TokenSettings> settings) : IToken
    {
        public string GenerateToken(UserSchema user)
        {
            string role = user.Role.ToString();
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(settings.CurrentValue.SecretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.Name, user.Name),
                    new Claim(ClaimTypes.Role, role)
                ]),

                Expires = DateTime.UtcNow.AddSeconds(600),

                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)

            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
