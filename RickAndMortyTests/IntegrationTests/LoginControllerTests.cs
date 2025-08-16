using System.Net;
using System.Net.Http.Json;
using Xunit;
using RickAndMortyDomain.User;

namespace RickAndMortyTests.IntegrationTests
{
    [Collection("IntegrationTests")]
    public class LoginControllerTests
    {
        private readonly HttpClient _client;

        public LoginControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task LoginWithValidUserkKey_ShouldReturnSuccess()
        {
            UserSchema userData = new UserSchema()
            {
                Name = "João",
                Password = "senha"
            };

            var user = await _client.PostAsJsonAsync("api/Authentication/Login", userData);
            Assert.Equal(HttpStatusCode.OK, user.StatusCode);

            var userKey = await user.Content.ReadAsStringAsync();
            Assert.NotNull(userKey);
            Assert.NotEmpty(userKey);
            Assert.Equal("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1bmlxdWVfbmFtZSI6ImFkbWluIiwicm9sZSI6Im1hbmFnZXIiLCJuYmYiOjE3NDQ5OTQxMDQsImV4cCI6MTc0NDk5NDQwNCwiaWF0IjoxNzQ0OTk0MTA0fQ.F7nxYgEdMsgDV3wOUub1gl5qg2dqOdCry2MeNKlLumI", userKey);
        }
        [Fact]
        public async Task LoginWithExpiredUserkKey_ShouldReturnSuccess()
        {
            UserSchema userData = new UserSchema()
            {
                Name = "Maria",
                Password = "password"
            };

            var user = await _client.PostAsJsonAsync("api/Authentication/Login", userData);
            Assert.Equal(HttpStatusCode.OK, user.StatusCode);

            var userKey = await user.Content.ReadAsStringAsync();
            Assert.NotNull(userKey);
            Assert.NotEmpty(userKey);
            Assert.NotEqual("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1bmlxdWVfbmFtZSI6InZpbmljaW5obyIsInJvbGUiOiJndWVzdCIsIm5iZiI6MTczNDA2NTQyMiwiZXhwIjoxNzM0MDY1NzIyLCJpYXQiOjE3MzQwNjU0MjJ9.7M-IUao-EWYWNcaXYyIPtWcSGef7zBdyecqMiXuY5b8", userKey);
        }
    }
}