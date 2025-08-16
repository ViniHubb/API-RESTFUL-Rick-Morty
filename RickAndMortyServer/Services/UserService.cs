using AutoMapper;
using RickAndMortyAuthentication.Interfaces;
using RickAndMortyData.Interfaces;
using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.ENUMs.User;
using RickAndMortyDomain.Records;
using RickAndMortyDomain.User;
using RickAndMortyService.Interfaces;


namespace RickAndMortyService.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userReporitory;
        private readonly IUserValidator _userValidator;
        private readonly IToken _token;
        private readonly IMapper _mapper;
 
        public UserService(
            IUserRepository userReporitory,
            IUserValidator userValidator,
            IToken token,
            IMapper mapper)
        {
            _userReporitory = userReporitory;
            _userValidator = userValidator;
            _token = token;
            _mapper = mapper;
        } 

        public async Task<string> GetUserUK(string name, string password)
        {
            if (!_userValidator.NameValidation(name)) 
            { 
                return "Nome invalido";
            }
            UserSchema? user = await _userReporitory.GetUserByLogin(name, password);
            if (user == null)
            {
                return "Nome ou senha incorretos";
            }
            if (user.ExpirationDate < DateTime.Now)
            {
                try
                {
                    string token = _token.GenerateToken(user);
                    user.ExpirationDate = DateTime.Now.AddSeconds(600);
                    user.UserKey = token;
                    _ = _userReporitory.UpdateUser(user);
                    return token;
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao gerar o token: " + ex.Message);
                }
            }
            if (string.IsNullOrEmpty(user.UserKey))
            {
                return "A chave do usuario está corrompida";
            }
            return user.UserKey;
        }

        public virtual async Task<UserDTO> GetUserByName(string? name)
        {
            UserDTO response = new();
            if (!_userValidator.NameValidation(name))
            {
                response.Error = true;
                response.Message = "O Nome é inválido";
                return response;
            }
            UserSchema? user = await _userReporitory.GetUserByName(name);
            if (user == null)
            {
                response.Error = true;
                response.Message = "User não encontrado para o nome: " + name;
                return response;
            }
            response = _mapper.Map<UserDTO>(user);
            response.Error = false;
            response.Message = "Sucesso";
            return response;
        }
        public virtual async Task<UserDTO> GetUserById(int id)
        {
            UserDTO response = new();
            if (!_userValidator.IdValidation(id))
            {
                response.Error = true;
                response.Message = "O ID é inválido";
                return response;
            }
            response = _mapper.Map<UserDTO>(await _userReporitory.GetUserById(id));
            if (response == null)
            {
                response = new()
                {
                    Error = true,
                    Message = "User não encontrado para o id: " + id
                };
                return response;
            }
            response.Error = false;
            response.Message = "Sucesso";
            return response;
        }
        public async Task<UserDTO> DeleteUser(int id)
        {
            UserDTO response = await GetUserById(id);
            if (response.Error)
            {
                return response;
            }
            await _userReporitory.DeleteUser(id);
            return response;
        }
        public async Task<UserDTO> CreateUser(UserRecord userNew)
        {
            UserDTO response = new();
            string prop = _userValidator.FullValidation(userNew);
            if (prop != "valid")
            {
                response.Error = true;
                response.Message = "A propriedade " + prop + " é inválida";
                return response;
            }
            response = await GetUserByName(userNew.Name);
            if (!response.Error)
            {
                response.Error = true;
                response.Message = "O Usuario " + userNew.Name + " já existe";
                return response;
            }

            UserSchema user = _mapper.Map<UserSchema>(userNew);

            bool exists = await _userReporitory.AnyUserExistsAsync();
            user.Role = exists ? EnumRole.guest : EnumRole.manager;

            await _userReporitory.CreateUser(user);
            response = _mapper.Map<UserDTO>(user);
            return response;
        }
        public async Task<UserDTO> UpdateUser(UserRecord userNew)
        {
            UserDTO response = new();
            string prop = _userValidator.FullValidation(userNew);
            if (prop != "valid")
            {
                response.Error = true;
                response.Message = "A propriedade " + prop + " é inválida";
                return response;
            }
            UserSchema? userOld = await _userReporitory.GetUserById(userNew.Id);
            if (userOld == null)
            {
                response.Error = true;
                response.Message = "User não encontrado para o id: " + userNew.Id;
                return response;
            }

            userOld.Name = userNew.Name;
            userOld.Password = userNew.Password;
            if (Enum.TryParse<EnumRole>(userNew.UserRole, out var roleParsed))
            {
                userOld.Role = roleParsed;
            }
            userOld = await _userReporitory.UpdateUser(userOld);
            response = _mapper.Map<UserDTO>(userOld);
            return response;
        }
    }
}