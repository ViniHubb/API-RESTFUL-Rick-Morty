using AutoMapper;
using Moq;
using RickAndMortyData.Interfaces;
using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.Location;
using RickAndMortyDomain.Records;
using RickAndMortyService.Interfaces;
using RickAndMortyService.Services;
using Xunit;

namespace RickAndMortyTests.UnitTests
{
    public class LocationServiceTests
    {
        private readonly Mock<LocationService> _locationServiceMock;
        private readonly Mock<ILocationRepository> _locationRepositoryMock;
        private readonly Mock<ILocationValidator> _locationValidatorMock;
        private readonly Mock<IAllServices> _allServicesMock;
        private readonly Mock<IMapper> _mapperMock;

        public LocationServiceTests()
        {
            _locationRepositoryMock = new Mock<ILocationRepository>();
            _locationValidatorMock = new Mock<ILocationValidator>();
            _allServicesMock = new Mock<IAllServices>();
            _mapperMock = new Mock<IMapper>();

            _locationServiceMock = new Mock<LocationService>(
                _locationRepositoryMock.Object,
                _locationValidatorMock.Object,
                _allServicesMock.Object,
                _mapperMock.Object
                )
            { CallBase = true };
        }

        [Fact]
        public async Task GetAllLocations_ShouldReturnListOfLocations()
        {
            var fakeLocations = new List<LocationSchema>
            {
                new() { Id = 1, Name = "Earth (C-137)", Type = "Planet", Dimension = "Dimension C-137"},
                new() { Id = 2, Name = "Cluster", Type = "Planet", Dimension = "unknown"}
            };

            var fakeLocationsDto = new List<LocationDTO>
            {
                new() { Id = 1, Name = "Earth (C-137)", Type = "Planet", Dimension = "Dimension C-137"},
                new() { Id = 2, Name = "Cluster", Type = "Planet", Dimension = "unknown"}
            };

            var fakeLocationsResponseDto = new LocationResponseDTO
            {
                LocationDTOs = fakeLocationsDto
            };

            _locationRepositoryMock.Setup(repo => repo.GetAllLocations()).ReturnsAsync(fakeLocations);
            _mapperMock.Setup(m => m.Map<List<LocationDTO>>(fakeLocations)).Returns(fakeLocationsDto);


            var result = await _locationServiceMock.Object.GetAllLocations();

            Assert.NotNull(result);
            Assert.Equal(2, result.LocationDTOs.Count);
            Assert.Equal("Earth (C-137)", result.LocationDTOs[0].Name);
            Assert.Equal("Cluster", result.LocationDTOs[1].Name);
        }

        [Fact]
        public async Task GetLocationById_ShouldReturnCorrectLocation()
        {
            int locationId = 1;

            var fakeLocation = new LocationSchema
            {
                Id = locationId,
                Name = "Earth (C-137)",
                Type = "Planet",
                Dimension = "Dimension C-137"
            };

            var fakeLocationDto = new LocationDTO
            {
                Id = locationId,
                Name = "Earth (C-137)",
                Type = "Planet",
                Dimension = "Dimension C-137"
            };

            var fakeLocationResponse = new LocationResponseDTO
            {
                LocationDTOs =
                [
                    fakeLocationDto
                ]
            };

            _locationValidatorMock
                .Setup(validator => validator.IdValidation(locationId))
                .Returns(true);

            _locationRepositoryMock
                .Setup(repo => repo.GetLocationById(locationId))
                .ReturnsAsync(fakeLocation);

            _mapperMock
                .Setup(m => m.Map<LocationDTO>(fakeLocation))
                .Returns(fakeLocationDto);

            var result = await _locationServiceMock.Object.GetLocationById(locationId);

            Assert.NotNull(result);
            Assert.Single(result.LocationDTOs);
            Assert.Equal(locationId, result.LocationDTOs[0].Id);
            Assert.Equal("Earth (C-137)", result.LocationDTOs[0].Name);
        }


        [Fact]
        public async Task DeleteLocation_ShouldReturnSuccessMessage_WhenLocationExists()
        {

            int locationId = 1;

            var fakeLocationResponse = new LocationResponseDTO
            {
                LocationDTOs = [
                    new LocationDTO
                    {
                        Id = locationId,
                        Name = "Earth (C-137)",
                        Type = "Planet",
                        Dimension = "Dimension C-137"
                    }
                ],
                Error = false,
                Message = ""
            };

            _locationServiceMock
                .Setup(service => service.GetLocationById(locationId))
                .ReturnsAsync(fakeLocationResponse);

            _locationRepositoryMock
                .Setup(repo => repo.DeleteLocation(locationId));


            var result = await _locationServiceMock.Object.DeleteLocation(locationId);

            Assert.NotNull(result);
            Assert.False(result.Error);
            Assert.Equal("Localização deletado", result.Message);
        }

        [Fact]
        public async Task CreateLocation_ShouldReturnSuccessMessage_WhenLocationExists()
        {
            var fakeLocationRecord = new LocationRecord
            {
                Name = "Earth (C-137)",
                Type = "Planet",
                Dimension = "Dimension C-137"
            };

            var fakeLocationSchema = new LocationSchema
            {
                Id = 1,
                Name = "Earth (C-137)",
                Type = "Planet",
                Dimension = "Dimension C-137"
            };

            var fakeLocationDTO = new LocationDTO
            {
                Id = 1,
                Name = "Earth (C-137)",
                Type = "Planet",
                Dimension = "Dimension C-137"
            };

            var fakeLocationResponseDTO = new LocationResponseDTO
            {
                Error = true,
                Message = "Personagem não encontrado para o nome: " + fakeLocationRecord.Name
            };

            _locationValidatorMock.Setup(validator => validator.FullValidation(fakeLocationRecord))
                .Returns("valid");

            _allServicesMock.Setup(service => service.GetLocationByName(fakeLocationRecord.Name))
                .ReturnsAsync(fakeLocationResponseDTO);

            _mapperMock.Setup(mapper => mapper.Map<LocationSchema>(fakeLocationRecord))
                .Returns(fakeLocationSchema);

            _mapperMock.Setup(mapper => mapper.Map<LocationDTO>(fakeLocationSchema))
                .Returns(fakeLocationDTO);

            var result = await _locationServiceMock.Object.CreateLocation(fakeLocationRecord);

            Assert.NotNull(result);
            Assert.Single(result.LocationDTOs);
            Assert.False(result.Error);
            Assert.Equal("", result.Message);
        }

        [Fact]
        public async Task UpdateLocation_ShouldReturnSuccessMessage_WhenLocationExists()
        {
            int locationId = 1;

            var fakeLocationRecord = new LocationRecord
            {
                Id = locationId,
                Name = "Earth (C-137)",
                Type = "Planet",
                Dimension = "Dimension C-137"
            };

            var fakeLocationSchema = new LocationSchema
            {
                Id = locationId,
                Name = "Earth (C-137)",
                Type = "Planet",
                Dimension = "Dimension C-137"
            };

            var fakeLocationDTO = new LocationDTO
            {
                Id = locationId,
                Name = "Earth (C-137)",
                Type = "Planet",
                Dimension = "Dimension C-137"
            };

            _locationValidatorMock.Setup(validator => validator.FullValidation(fakeLocationRecord))
                .Returns("valid");

            _locationRepositoryMock.Setup(repo => repo.GetLocationById(fakeLocationRecord.Id))
                .ReturnsAsync(fakeLocationSchema);

            _locationRepositoryMock.Setup(repo => repo.UpdateLocation(fakeLocationSchema));

            var result = await _locationServiceMock.Object.UpdateLocation(fakeLocationRecord);

            Assert.NotNull(result);
            Assert.Single(result.LocationDTOs);
            Assert.False(result.Error);
        }
    }
}
