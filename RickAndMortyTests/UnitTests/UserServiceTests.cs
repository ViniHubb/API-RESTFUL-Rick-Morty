using AutoMapper;
using Moq;
using RickAndMortyAuthentication.Interfaces;
using RickAndMortyData.Interfaces;
using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.ENUMs.User;
using RickAndMortyDomain.Records;
using RickAndMortyDomain.User;
using RickAndMortyService.Interfaces;
using RickAndMortyService.Services;
using Xunit;

namespace RickAndMortyTests.UnitTests
{
    public class UserServiceTests
    {
        private readonly Mock<UserService> _userServiceMock;
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IUserValidator> _userValidatorMock;
        private readonly Mock<IToken> _tokenMock;
        private readonly Mock<IMapper> _mapperMock;

        public UserServiceTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _userValidatorMock = new Mock<IUserValidator>();
            _tokenMock = new Mock<IToken>();
            _mapperMock = new Mock<IMapper>();
            _userServiceMock = new Mock<UserService>(
                _userRepositoryMock.Object,
                _userValidatorMock.Object,
                _tokenMock.Object,
                _mapperMock.Object
            )
            { CallBase = true };
        }

        [Fact]
        public async Task GetNewUserUK_ShouldReturnCorrectUserKey()
        {
            string name = "Rick";
            string password = "123456";

            UserSchema fakeUserSchema = new UserSchema
            {
                Id = 1,
                Name = "Rick",
                Password = "123456",
                ExpirationDate = DateTime.Now,
                UserKey = ""
            };

            _userValidatorMock.Setup(validator => validator.NameValidation(name))
                .Returns(true);

            _userRepositoryMock.Setup(repo => repo.GetUserByLogin(name, password))
                .ReturnsAsync(fakeUserSchema);

            _tokenMock.Setup(tk => tk.GenerateToken(fakeUserSchema))
                .Returns("fedkpShr4V8XaU7oVJsjT9zZvlR87dGDgXkv1dbsKyQKe7xmhrBaEQUfFB0uLA5z");

            var result = await _userServiceMock.Object.GetUserUK(name, password);

            Assert.NotNull(result);
            Assert.Equal("fedkpShr4V8XaU7oVJsjT9zZvlR87dGDgXkv1dbsKyQKe7xmhrBaEQUfFB0uLA5z", result);
        }

        [Fact]
        public async Task GetActualUserUK_ShouldReturnCorrectUserKey()
        {
            string name = "Rick";
            string password = "123456";

            UserSchema fakeUserSchema = new UserSchema
            {
                Id = 1,
                Name = "Rick",
                Password = "123456",
                ExpirationDate = DateTime.Now.AddSeconds(10),
                UserKey = "fedkpShr4V8XaU7oVJsjT9zZvlR87dGDgXkv1dbsKyQKe7xmhrBaEQUfFB0uLA5z"
            };

            _userValidatorMock.Setup(validator => validator.NameValidation(name))
                .Returns(true);

            _userRepositoryMock.Setup(repo => repo.GetUserByLogin(name, password))
                .ReturnsAsync(fakeUserSchema);

            var result = await _userServiceMock.Object.GetUserUK(name, password);

            Assert.NotNull(result);
            Assert.Equal("fedkpShr4V8XaU7oVJsjT9zZvlR87dGDgXkv1dbsKyQKe7xmhrBaEQUfFB0uLA5z", result);
        }

        [Fact]
        public async Task GetUserByName_ShouldReturnCorrectUser()
        {
            string name = "Rick";

            UserSchema fakeUserSchema = new UserSchema
            {
                Id = 1,
                Name = "Rick",
                Password = "123456",
                ExpirationDate = DateTime.Now,
                UserKey = ""
            };

            UserDTO fakeUserDTO = new UserDTO
            {
                Id = 1,
                Name = "Rick",
                Password = "123456",
                ExpirationDate = DateTime.Now,
                UserKey = ""
            };

            _userValidatorMock.Setup(validator => validator.NameValidation(name))
                .Returns(true);

            _userRepositoryMock.Setup(repo => repo.GetUserByName(name))
                .ReturnsAsync(fakeUserSchema);

            _mapperMock.Setup(m => m.Map<UserDTO>(fakeUserSchema))
                .Returns(fakeUserDTO);

            var result = await _userServiceMock.Object.GetUserByName(name);

            Assert.NotNull(result);
            Assert.False(result.Error);
            Assert.Equal(fakeUserDTO, result);
            Assert.Equal("Sucesso", result.Message);
        }

        [Fact]
        public async Task GetUserById_ShouldReturnCorrectUser()
        {
            int id = 1;

            UserSchema fakeUserSchema = new UserSchema
            {
                Id = 1,
                Name = "Rick",
                Password = "123456",
                ExpirationDate = DateTime.Now,
                UserKey = ""
            };
            UserDTO fakeUserDTO = new UserDTO
            {
                Id = 1,
                Name = "Rick",
                Password = "123456",
                ExpirationDate = DateTime.Now,
                UserKey = ""
            };

            _userValidatorMock.Setup(validator => validator.IdValidation(id))
                .Returns(true);

            _userRepositoryMock.Setup(repo => repo.GetUserById(id))
                .ReturnsAsync(fakeUserSchema);

            _mapperMock.Setup(m => m.Map<UserDTO>(fakeUserSchema))
                .Returns(fakeUserDTO);

            var result = await _userServiceMock.Object.GetUserById(id);

            Assert.NotNull(result);
            Assert.False(result.Error);
            Assert.Equal(fakeUserDTO, result);
            Assert.Equal("Sucesso", result.Message);
        }

        [Fact]
        public async Task DeleteUser_ShouldReturnSuccessMessage_WhenUserExists()
        {
            int id = 1;

            UserSchema fakeUserSchema = new UserSchema
            {
                Id = 1,
                Name = "Rick",
                Password = "123456",
                ExpirationDate = DateTime.Now,
                UserKey = ""
            };
            UserDTO fakeUserDTO = new UserDTO
            {
                Id = 1,
                Name = "Rick",
                Password = "123456",
                ExpirationDate = DateTime.Now,
                UserKey = ""
            };

            _userServiceMock.Setup(service => service.GetUserById(id))
                .ReturnsAsync(fakeUserDTO);

            var result = await _userServiceMock.Object.DeleteUser(id);

            Assert.NotNull(result);
            Assert.False(result.Error);
        }

        [Fact]
        public async Task CreateUser_ShouldReturnSuccessMessage_WhenUserExists()
        {
            UserRecord userNew = new UserRecord
            {
                Name = "Rick",
                Password = "123456"
            };
            UserSchema fakeUserSchema = new UserSchema
            {
                Id = 1,
                Name = "Rick",
                Password = "123456",
                ExpirationDate = DateTime.Now,
                UserKey = ""
            };
            UserDTO fakeUserDTO = new UserDTO
            {
                Id = 1,
                Name = "Rick",
                Password = "123456",
                ExpirationDate = DateTime.Now,
                UserKey = ""
            };

            _userValidatorMock.Setup(validator => validator.FullValidation(userNew))
                .Returns("valid");

            _userServiceMock.Setup(service => service.GetUserByName(userNew.Name))
                .ReturnsAsync(new UserDTO { Error = true });

            _userRepositoryMock.Setup(repo => repo.CreateUser(fakeUserSchema))
                .ReturnsAsync(fakeUserSchema);

            _mapperMock.Setup(m => m.Map<UserSchema>(userNew))
                .Returns(fakeUserSchema);

            _mapperMock.Setup(m => m.Map<UserDTO>(fakeUserSchema))
                .Returns(fakeUserDTO);

            var result = await _userServiceMock.Object.CreateUser(userNew);


            Assert.NotNull(result);
            Assert.False(result.Error);
        }

        [Fact]
        public async Task UpdateUser_ShouldReturnSuccessMessage_WhenUserExists()
        {
            UserRecord userNew = new UserRecord
            {
                Id = 1,
                Name = "Rick Novo",
                Password = "654321",
                UserRole = "manager",
                ExpirationDate = DateTime.Now,
                UserKey = ""
            };
            UserSchema userOld = new UserSchema
            {
                Id = 1,
                Name = "Rick",
                Password = "123456",
                Role = EnumRole.guest,
                ExpirationDate = DateTime.Now,
                UserKey = ""
            };
            UserDTO fakeUserDTO = new UserDTO
            {
                Id = 1,
                Name = "Rick Novo",
                Password = "654321",
                Role = "manager",
                ExpirationDate = DateTime.Now,
                UserKey = ""
            };

            _userValidatorMock.Setup(validator => validator.FullValidation(userNew))
                .Returns("valid");

            _userRepositoryMock.Setup(repo => repo.GetUserById(userNew.Id))
                .ReturnsAsync(userOld);

            _userRepositoryMock.Setup(repo => repo.UpdateUser(userOld))
                .ReturnsAsync(userOld);

            _mapperMock.Setup(m => m.Map<UserDTO>(userOld))
                .Returns(fakeUserDTO);

            var result = await _userServiceMock.Object.UpdateUser(userNew);

            Assert.NotNull(result);
            Assert.False(result.Error);
            Assert.Equal(result.Name, userNew.Name);
            Assert.Equal(result.Password, userNew.Password);
            Assert.Equal(result.Role, userNew.UserRole);
        }
    }
}
