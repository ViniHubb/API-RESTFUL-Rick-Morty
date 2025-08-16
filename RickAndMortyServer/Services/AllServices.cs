using AutoMapper;
using RickAndMortyData.Interfaces;
using RickAndMortyData.Repositories;
using RickAndMortyDomain.DTOs;
using RickAndMortyService.Interfaces;

namespace RickAndMortyService.Services
{
    public class AllServices : IAllServices
    {
        private readonly ICharacterRepository _characterReporitory;
        private readonly ICharacterValidator _characterValidator;
        private readonly ILocationRepository _locationReporitory;
        private readonly ILocationValidator _locationValidator;
        private readonly IMapper _mapper;

        public AllServices(
            ICharacterRepository characterReporitory,
            ICharacterValidator characterValidator,
            ILocationRepository locationReporitory,
            ILocationValidator locationValidator,
            IMapper mapper)
        {
            _characterReporitory = characterReporitory;
            _characterValidator = characterValidator;
            _locationReporitory = locationReporitory;
            _locationValidator = locationValidator;
            _mapper = mapper;

        }

        public async Task<CharacterResponseDTO> GetCharacterByName(string? name)
        {
            CharacterResponseDTO response = new();
            if (!_characterValidator.NameValidation(name))
            {
                response.Error = true;
                response.Message = "O nome é inválido";
                return response;
            }

            CharacterDTO character = _mapper.Map<CharacterDTO>(await _characterReporitory.GetCharacterByName(name));
            if (character == null)
            {
                response.Error = true;
                response.Message = "Personagem não encontrado para o nome: " + name;
                return response;
            }
            response.Error = false;
            response.CharacterDTOs.Add(character);
            return response;
        }
        public async Task<LocationResponseDTO> GetLocationByName(string? name)
        {
            LocationResponseDTO response = new();

            if (!_locationValidator.NameValidation(name))
            {
                response.Error = true;
                response.Message = "O nome é inválido";
                return response;
            }

            LocationDTO? location = _mapper.Map<LocationDTO>(await _locationReporitory.GetLocationByName(name));
            if (location == null)
            {
                response.Error = true;
                response.Message = "Localizacao não encontrada para o nome: " + name;
                return response;
            }
            response.Error = false;
            response.LocationDTOs.Add(location);
            return response;
        }
    }
}
