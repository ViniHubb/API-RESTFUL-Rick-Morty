using System.Net;
using System.Net.Http.Json;
using Xunit;
using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.Records;

namespace RickAndMortyTests.IntegrationTests
{
    [Collection("IntegrationTests")]
    public class CharacterControllerTests
    {
        private readonly HttpClient _client;
        public CharacterControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAllCharacters_ShouldReturnSuccess()
        {
            var response = await _client.GetAsync("api/character/GetAll");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var characters = await response.Content.ReadFromJsonAsync<CharacterResponseDTO>();
            Assert.NotNull(characters);
            Assert.NotEmpty(characters.CharacterDTOs);
        }
        [Fact]
        public async Task GetIdCharacter_ShouldReturnSuccess()
        {
            var response = await _client.GetAsync("api/Character/GetId?id=1");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var character = await response.Content.ReadFromJsonAsync<CharacterResponseDTO>();
            Assert.NotNull(character);
            Assert.Equal("Rick", character.CharacterDTOs.First().Name);
        }
        [Fact]
        public async Task CreateCharacter_ShouldReturnSuccess()
        {
            CharacterRecord fakeCharacter = new CharacterRecord
            {
                Name = "Beth",
                Status = "Alive",
                Species = "Human",
                Type = "",
                Gender = "Female",
                Image = "https://rickandmortyapi.com/api/character/avatar/4.jpeg",
                LocationId = 1
            };

            var response = await _client.PostAsJsonAsync("api/character/Create", fakeCharacter);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var character = await response.Content.ReadFromJsonAsync<CharacterResponseDTO>();
            Assert.NotNull(character);
            Assert.Equal("Beth", character.CharacterDTOs.First().Name);
        }
        [Fact]
        public async Task DeleteCharacter_ShouldReturnSuccess()
        {
            var response = await _client.DeleteAsync("api/character/Delete?id=2");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var character = await response.Content.ReadFromJsonAsync<CharacterResponseDTO>();
            Assert.NotNull(character);
            Assert.Equal("Morty", character.CharacterDTOs.First().Name);
        }
        [Fact]
        public async Task UpdateCharacter_ShouldReturnSuccess()
        {
            CharacterRecord fakeCharacter = new CharacterRecord
            {
                Id = 3,
                Name = "Jerry",
                Status = "Alive",
                Species = "Human",
                Type = "",
                Gender = "Male",
                Image = "https://rickandmortyapi.com/api/character/avatar/5.jpeg",
                LocationId = 1
            };

            var response = await _client.PatchAsJsonAsync("api/character/Update", fakeCharacter);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var character = await response.Content.ReadFromJsonAsync<CharacterResponseDTO>();
            Assert.NotNull(character);
            Assert.Equal("Jerry", character.CharacterDTOs.First().Name);
        }
    }
}
