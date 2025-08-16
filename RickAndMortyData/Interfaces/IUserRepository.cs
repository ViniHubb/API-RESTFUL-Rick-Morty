using RickAndMortyDomain.User;

namespace RickAndMortyData.Interfaces
{
    public interface IUserRepository
    {
        public Task<bool> AnyUserExistsAsync();
        public Task<UserSchema?> GetUserById(int id);
        public Task<UserSchema?> GetUserByName(string? name);
        public Task<UserSchema?> GetUserByLogin(string name, string password);
        public Task<UserSchema> CreateUser(UserSchema User);
        public Task<UserSchema?> DeleteUser(int id);
        public Task<UserSchema> UpdateUser(UserSchema UserNew);
    }
}