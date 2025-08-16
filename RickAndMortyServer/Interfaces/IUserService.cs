using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.Records;

namespace RickAndMortyService.Interfaces
{
    public interface IUserService
    {
        public Task<string> GetUserUK(string name, string password);
        public Task<UserDTO> GetUserByName(string name);
        public Task<UserDTO> GetUserById(int id);
        public Task<UserDTO> CreateUser(UserRecord chartacterNew);
        public Task<UserDTO> DeleteUser(int id);
        public Task<UserDTO> UpdateUser(UserRecord chartacterNew);
    }
}