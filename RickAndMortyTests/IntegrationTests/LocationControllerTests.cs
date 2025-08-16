using System.Net;
using System.Net.Http.Json;
using Xunit;
using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.Records;

namespace RickAndMortyTests.IntegrationTests
{
    [Collection("IntegrationTests")]
    public class LocationControllerTests
    {
        private readonly HttpClient _client;

        public LocationControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAllLocations_ShouldReturnSuccess()
        {
            var response = await _client.GetAsync("api/location/GetAll");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var locations = await response.Content.ReadFromJsonAsync<LocationResponseDTO>();
            Assert.NotNull(locations);
            Assert.NotEmpty(locations.LocationDTOs);
        }
        [Fact]
        public async Task GetIdLocation_ShouldReturnSuccess()
        {
            var response = await _client.GetAsync("api/Location/GetId?id=1");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var location = await response.Content.ReadFromJsonAsync<LocationResponseDTO>();
            Assert.NotNull(location);
            Assert.Equal("Earth", location.LocationDTOs.First().Name);
        }
        [Fact]
        public async Task CreateLocation_ShouldReturnSuccess()
        {
            LocationRecord fakeLocation = new LocationRecord
            {
                Name = "Saturn",
                Type = "Planet",
                Dimension = "Dimension C-137"
            };

            var response = await _client.PostAsJsonAsync("api/location/Create", fakeLocation);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var location = await response.Content.ReadFromJsonAsync<LocationResponseDTO>();
            Assert.NotNull(location);
            Assert.Equal("Saturn", location.LocationDTOs.First().Name);
        }
        [Fact]
        public async Task DeleteLocation_ShouldReturnSuccess()
        {
            var response = await _client.DeleteAsync("api/location/Delete?id=2");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var location = await response.Content.ReadFromJsonAsync<LocationResponseDTO>();
            Assert.NotNull(location);
            Assert.Equal("Mars", location.LocationDTOs.First().Name);
        }
        [Fact]
        public async Task UpdateLocation_ShouldReturnSuccess()
        {
            LocationRecord fakeLocation = new LocationRecord
            {
                Id = 3,
                Name = "Sun",
                Type = "Star",
                Dimension = "Dimension C-137"
            };

            var response = await _client.PatchAsJsonAsync("api/location/Update", fakeLocation);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var location = await response.Content.ReadFromJsonAsync<LocationResponseDTO>();
            Assert.NotNull(location);
            Assert.Equal("Sun", location.LocationDTOs.First().Name);
            Assert.Equal("Star", location.LocationDTOs.First().Type);
        }
    }
}
