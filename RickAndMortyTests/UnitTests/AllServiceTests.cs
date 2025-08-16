using AutoMapper;
using Moq;
using RickAndMortyData.Interfaces;
using RickAndMortyDomain.Character;
using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.ENUMs.Character;
using RickAndMortyDomain.Location;
using RickAndMortyService.Interfaces;
using RickAndMortyService.Services;
using Xunit;

namespace RickAndMortyTests.UnitTests
{
    public class AllServiceTests
    {
        private readonly Mock<AllServices> _allServiceMock;
        private readonly Mock<ICharacterRepository> _characterReporitoryMock;
        private readonly Mock<ICharacterValidator> _characterValidatorMock;
        private readonly Mock<ILocationRepository> _locationReporitoryMock;
        private readonly Mock<ILocationValidator> _locationValidatorMock;
        private readonly Mock<IMapper> _mapperMock;

        public AllServiceTests()
        {
            _characterReporitoryMock = new Mock<ICharacterRepository>();
            _characterValidatorMock = new Mock<ICharacterValidator>();
            _locationReporitoryMock = new Mock<ILocationRepository>();
            _locationValidatorMock = new Mock<ILocationValidator>();
            _mapperMock = new Mock<IMapper>();

            _allServiceMock = new Mock<AllServices>(
                _characterReporitoryMock.Object,
                _characterValidatorMock.Object,
                _locationReporitoryMock.Object,
                _locationValidatorMock.Object,
                _mapperMock.Object
            )
            { CallBase = true };
        }

        [Fact]
        public async Task GetCharacterByName_ShouldReturnCorrectCharacter()
        {
            string name = "Rick";

            CharacterSchema fakeCharcterSchema = new CharacterSchema
            {
                Id = 1,
                Name = "Rick",
                Status = EnumStatus.Alive,
                Species = "Human",
                Type = "",
                Gender = EnumGenders.Male,
                Image = "https://rickandmortyapi.com/api/character/avatar/1.jpeg",
                LocationId = 1
            };

            CharacterDTO fakeCharcterDTO = new CharacterDTO
            {
                Id = 1,
                Name = "Rick",
                Status = "Alive",
                Species = "Human",
                Type = "",
                Gender = "Male",
                Image = "https://rickandmortyapi.com/api/character/avatar/1.jpeg",
                LocationId = 1
            };

            _characterValidatorMock.Setup(validator => validator.NameValidation(name))
                .Returns(true);

            _characterReporitoryMock.Setup(repo => repo.GetCharacterByName(name))
                .ReturnsAsync(fakeCharcterSchema);

            _mapperMock.Setup(m => m.Map<CharacterDTO>(fakeCharcterSchema))
                .Returns(fakeCharcterDTO);

            var result = await _allServiceMock.Object.GetCharacterByName(name);

            Assert.False(result.Error);
            Assert.Equal(name, result.CharacterDTOs[0].Name);
            Assert.Equal(fakeCharcterDTO, result.CharacterDTOs[0]);
        }

        [Fact]
        public async Task GetLocationByName_ShouldReturnCorrectCharacter()
        {
            string name = "Earth";

            LocationSchema fakeLocationSchema = new LocationSchema
            {
                Id = 1,
                Name = "Earth",
                Type = "Planet",
                Dimension = "Dimension C-137",
            };

            LocationDTO fakeLocationDTO = new LocationDTO
            {
                Id = 1,
                Name = "Earth",
                Type = "Planet",
                Dimension = "Dimension C-137",
            };

            _locationValidatorMock.Setup(validator => validator.NameValidation(name))
                .Returns(true);

            _locationReporitoryMock.Setup(repo => repo.GetLocationByName(name))
                .ReturnsAsync(fakeLocationSchema);

            _mapperMock.Setup(m => m.Map<LocationDTO>(fakeLocationSchema))
                .Returns(fakeLocationDTO);

            var result = await _allServiceMock.Object.GetLocationByName(name);

            Assert.False(result.Error);
            Assert.Equal(name, result.LocationDTOs[0].Name);
            Assert.Equal(fakeLocationDTO, result.LocationDTOs[0]);
        }
    }
}
