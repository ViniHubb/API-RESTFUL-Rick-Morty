using AutoMapper;
using Moq;
using RickAndMortyData.Interfaces;
using RickAndMortyDomain.Character;
using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.ENUMs.Character;
using RickAndMortyDomain.Records;
using RickAndMortyService.Interfaces;
using RickAndMortyService.Services;
using Xunit;

namespace RickAndMortyTests.UnitTests
{
    public class CharacterServiceTests
    {
        private readonly Mock<CharacterService> _characterServiceMock;
        private readonly Mock<ICharacterRepository> _characterRepositoryMock;
        private readonly Mock<ICharacterValidator> _characterValidatorMock;
        private readonly Mock<IAllServices> _allServicesMock;
        private readonly Mock<IMapper> _mapperMock;

        public CharacterServiceTests()
        {
            _characterRepositoryMock = new Mock<ICharacterRepository>();
            _characterValidatorMock = new Mock<ICharacterValidator>();
            _allServicesMock = new Mock<IAllServices>();
            _mapperMock = new Mock<IMapper>();

            _characterServiceMock = new Mock<CharacterService>(
                _characterRepositoryMock.Object,
                _characterValidatorMock.Object,
                _allServicesMock.Object,
                _mapperMock.Object
            )
            { CallBase = true };
        }

        [Fact]
        public async Task GetAllCharacters_ShouldReturnListOfCharacters()
        {
            var fakeCharacters = new List<CharacterSchema>
            {
                new() { Id = 1, Name = "Rick Sanchez", Status = EnumStatus.Alive, Species = "Human", Type = "", Gender = EnumGenders.Male, Image = "https://rickandmortyapi.com/api/character/avatar/1.jpeg", LocationId = 1},
                new() { Id = 2, Name = "Morty Smith", Status = EnumStatus.Alive, Species = "Human", Type = "", Gender = EnumGenders.Male, Image = "https://rickandmortyapi.com/api/character/avatar/2.jpeg", LocationId = 1}
            };

            var fakeCharactersDto = new List<CharacterDTO>
            {
                new() { Id = 1, Name = "Rick Sanchez", Status = "Alive", Species = "Human", Type = "", Gender = "Male", Image = "https://rickandmortyapi.com/api/character/avatar/1.jpeg", LocationId = 1 },
                new() { Id = 2, Name = "Morty Smith", Status = "Alive", Species = "Human", Type = "", Gender = "Male", Image = "https://rickandmortyapi.com/api/character/avatar/2.jpeg", LocationId = 1 }
            };

            var fakeCharactersResponseDto = new CharacterResponseDTO
            {
                CharacterDTOs = fakeCharactersDto
            };

            _characterRepositoryMock.Setup(repo => repo.GetAllCharacters()).ReturnsAsync(fakeCharacters);
            _mapperMock.Setup(m => m.Map<List<CharacterDTO>>(fakeCharacters)).Returns(fakeCharactersDto);


            var result = await _characterServiceMock.Object.GetAllCharacters();

            Assert.NotNull(result);
            Assert.Equal(2, result.CharacterDTOs.Count);
            Assert.Equal("Rick Sanchez", result.CharacterDTOs[0].Name);
            Assert.Equal("Morty Smith", result.CharacterDTOs[1].Name);
        }

        [Fact]
        public async Task GetCharacterById_ShouldReturnCorrectCharacter()
        {
            int characterId = 1;

            var fakeCharacter = new CharacterSchema
            {
                Id = characterId,
                Name = "Rick Sanchez",
                Status = EnumStatus.Alive,
                Species = "Human",
                Gender = EnumGenders.Male,
                Type = "",
                Image = "https://rickandmortyapi.com/api/character/avatar/1.jpeg",
                LocationId = 1
            };

            var fakeCharacterDto = new CharacterDTO
            {
                Id = characterId,
                Name = "Rick Sanchez",
                Status = "Alive",
                Species = "Human",
                Gender = "Male",
                Type = "",
                Image = "https://rickandmortyapi.com/api/character/avatar/1.jpeg",
                LocationId = 1
            };

            var fakeCharacterResponse = new CharacterResponseDTO
            {
                CharacterDTOs =
                [
                    fakeCharacterDto
                ]
            };

            _characterValidatorMock
                .Setup(validator => validator.IdValidation(characterId))
                .Returns(true);

            _characterRepositoryMock
                .Setup(repo => repo.GetCharacterById(characterId))
                .ReturnsAsync(fakeCharacter);

            _mapperMock
                .Setup(m => m.Map<CharacterDTO>(fakeCharacter))
                .Returns(fakeCharacterDto);

            var result = await _characterServiceMock.Object.GetCharacterById(characterId);

            Assert.NotNull(result);
            Assert.Single(result.CharacterDTOs);
            Assert.Equal(characterId, result.CharacterDTOs[0].Id);
            Assert.Equal("Rick Sanchez", result.CharacterDTOs[0].Name);
        }


        [Fact]
        public async Task DeleteCharacter_ShouldReturnSuccessMessage_WhenCharacterExists()
        {
            int characterId = 1;

            var fakeCharacterResponse = new CharacterResponseDTO
            {
                CharacterDTOs =
                [
                    new CharacterDTO
                    {
                        Id = 1,
                        Name = "Rick Sanchez",
                        Status = "Alive",
                        Species = "Human",
                        Type = "",
                        Gender = "Male",
                        Image = "https://rickandmortyapi.com/api/character/avatar/1.jpeg",
                        LocationId = 1
                    }
                ],
                Error = false,
                Message = ""
            };

            _characterServiceMock.Setup(service => service.GetCharacterById(characterId))
                .ReturnsAsync(fakeCharacterResponse);

            _characterRepositoryMock
                .Setup(repo => repo.DeleteCharacter(characterId));

            var result = await _characterServiceMock.Object.DeleteCharacter(characterId);

            Assert.NotNull(result);
            Assert.False(result.Error);
            Assert.Equal("Personagem deletado", result.Message);
        }

        [Fact]
        public async Task CreateCharacter_ShouldReturnSuccessMessage_WhenCharacterExists()
        {
            var fakeCharacterRecord = new CharacterRecord
            {
                Id = 1,
                Name = "Rick Sanchez",
                Status = "Alive",
                Species = "Human",
                Type = "",
                Gender = "Male",
                Image = "https://rickandmortyapi.com/api/character/avatar/1.jpeg",
                LocationId = 1
            };

            var fakeCharacterSchema = new CharacterSchema
            {
                Id = 1,
                Name = "Rick Sanchez",
                Status = EnumStatus.Alive,
                Species = "Human",
                Type = "",
                Gender = EnumGenders.Male,
                Image = "https://rickandmortyapi.com/api/character/avatar/1.jpeg",
                LocationId = 1
            };

            var fakeCharacterDTO = new CharacterDTO
            {
                Id = 1,
                Name = "Rick Sanchez",
                Status = "Alive",
                Species = "Human",
                Type = "",
                Gender = "Male",
                Image = "https://rickandmortyapi.com/api/character/avatar/1.jpeg",
                LocationId = 1
            };

            var fakeCharacterResponseDTO = new CharacterResponseDTO
            {
                Error = true,
                Message = "Personagem não encontrado para o nome: " + fakeCharacterRecord.Name
            };

            _characterValidatorMock.Setup(validator => validator.FullValidation(fakeCharacterRecord))
                .Returns("valid");

            _allServicesMock.Setup(service => service.GetCharacterByName(fakeCharacterRecord.Name))
                .ReturnsAsync(fakeCharacterResponseDTO);

            _mapperMock.Setup(mapper => mapper.Map<CharacterSchema>(fakeCharacterRecord))
                .Returns(fakeCharacterSchema);

            _mapperMock.Setup(mapper => mapper.Map<CharacterDTO>(fakeCharacterSchema))
                .Returns(fakeCharacterDTO);

            var result = await _characterServiceMock.Object.CreateCharacter(fakeCharacterRecord);

            Assert.NotNull(result);
            Assert.Single(result.CharacterDTOs);
            Assert.False(result.Error);
            Assert.Equal("", result.Message);
        }

        [Fact]
        public async Task UpdateCharacter_ShouldReturnSuccessMessage_WhenCharacterExists()
        {

            int characterId = 1;

            var fakeCharacterRecord = new CharacterRecord
            {
                Id = characterId,
                Name = "Rick Sanchez",
                Status = "Alive",
                Species = "Human",
                Type = "",
                Gender = "Male",
                Image = "https://rickandmortyapi.com/api/character/avatar/1.jpeg",
                LocationId = 1
            };

            var fakeCharacterSchema = new CharacterSchema
            {
                Id = characterId,
                Name = "Rick Sanchez",
                Status = EnumStatus.Alive,
                Species = "Human",
                Type = "",
                Gender = EnumGenders.Male,
                Image = "https://rickandmortyapi.com/api/character/avatar/1.jpeg",
                LocationId = 1
            };

            var fakeCharacterDTO = new CharacterDTO
            {
                Id = characterId,
                Name = "Rick Sanchez",
                Status = "Alive",
                Species = "Human",
                Type = "",
                Gender = "Male",
                Image = "https://rickandmortyapi.com/api/character/avatar/1.jpeg",
                LocationId = 1
            };

            _characterValidatorMock.Setup(validator => validator.FullValidation(fakeCharacterRecord))
                .Returns("valid");

            _characterRepositoryMock.Setup(repo => repo.GetCharacterById(fakeCharacterRecord.Id))
                .ReturnsAsync(fakeCharacterSchema);

            _characterRepositoryMock.Setup(repo => repo.UpdateCharacter(fakeCharacterSchema));

            var result = await _characterServiceMock.Object.UpdateCharacter(fakeCharacterRecord);

            Assert.NotNull(result);
            Assert.Single(result.CharacterDTOs);
            Assert.False(result.Error);
        }
    }
}
