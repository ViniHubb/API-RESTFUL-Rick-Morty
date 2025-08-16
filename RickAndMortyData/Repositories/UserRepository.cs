using Microsoft.EntityFrameworkCore;
using RickAndMortyData.Data;
using RickAndMortyData.Interfaces;
using RickAndMortyDomain.User;

namespace RickAndMortyData.Repositories
{
    public class UserRepository(RickAndMortyDBContext rickAndMoryDBContext) : IUserRepository
    {
        public async Task<bool> AnyUserExistsAsync()
        {
            return await rickAndMoryDBContext.Users.AnyAsync();
        }
        public Task<UserSchema?> GetUserByName(string? name)
        {
            return rickAndMoryDBContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Name == name);
        }
        public Task<UserSchema?> GetUserById(int id)
        {
            return rickAndMoryDBContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        }
        public Task<UserSchema?> GetUserByLogin(string name, string password)
        {
            return rickAndMoryDBContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Name == name && x.Password == password);
        }
        public async Task<UserSchema?> DeleteUser(int id)
        {
            UserSchema? User = await GetUserById(id);
            if (User != null)
            {
                rickAndMoryDBContext.Users.Remove(User);
                await rickAndMoryDBContext.SaveChangesAsync();
            }
            return User;
        }
        public async Task<UserSchema> CreateUser(UserSchema User)
        {
            await rickAndMoryDBContext.Users.AddAsync(User);
            await rickAndMoryDBContext.SaveChangesAsync();
            return User;
        }
        public async Task<UserSchema> UpdateUser(UserSchema UserNew)
        {
            rickAndMoryDBContext.Users.Update(UserNew);
            await rickAndMoryDBContext.SaveChangesAsync();
            return UserNew;
        }
    }
}