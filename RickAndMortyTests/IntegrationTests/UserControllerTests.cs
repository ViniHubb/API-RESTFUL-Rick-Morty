using System.Net;
using System.Net.Http.Json;
using Xunit;
using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.Records;

namespace RickAndMortyTests.IntegrationTests
{
    [Collection("IntegrationTests")]
    public class UserControllerTests
    {
        private readonly HttpClient _client;

        public UserControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetUser_ShouldReturnSuccess()
        {
            var response = await _client.GetAsync("api/User/GetId?id=1");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var user = await response.Content.ReadFromJsonAsync<UserDTO>();
            Assert.NotNull(user);
            Assert.Equal("João", user.Name);
        }
        [Fact]
        public async Task CreateUser_ShouldReturnSuccess()
        {
            UserRecord fakeUser = new UserRecord
            {
                Name = "Piguimeu",
                Password = "Pequeno123"
            };

            var response = await _client.PostAsJsonAsync("api/user/Create", fakeUser);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var user = await response.Content.ReadFromJsonAsync<UserDTO>();
            Assert.NotNull(user);
            Assert.Equal("Piguimeu", user.Name);
            Assert.Equal("Pequeno123", user.Password);
            Assert.Equal("guest", user.Role);
        }
        [Fact]
        public async Task DeleteUser_ShouldReturnSuccess()
        {
            var response = await _client.DeleteAsync("api/user/Delete?id=2");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var user = await response.Content.ReadFromJsonAsync<UserDTO>();
            Assert.NotNull(user);
            Assert.Equal("Maria", user.Name);
        }
        [Fact]
        public async Task UpdateUser_ShouldReturnSuccess()
        {
            UserRecord fakeCharacter = new UserRecord
            {
                Id = 3,
                Name = "Creusa",
                Password = "Bela321"
            };

            var response = await _client.PatchAsJsonAsync("api/user/Update", fakeCharacter);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var user = await response.Content.ReadFromJsonAsync<UserDTO>();
            Assert.NotNull(user);
            Assert.Equal("Creusa", user.Name);
            Assert.Equal("Bela321", user.Password);
            Assert.Equal("manager", user.Role);
        }
    }
}
