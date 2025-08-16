using AutoMapper;
using RickAndMortyCache.Interfaces;
using RickAndMortyData.Interfaces;
using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.Location;
using RickAndMortyDomain.Records;
using RickAndMortyService.Interfaces;

namespace RickAndMortyService.Services
{
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _locationReporitory;
        private readonly ILocationValidator _locationValidator;
        private readonly IAllServices _allServices;
        private readonly IMapper _mapper;

        public LocationService(
            ILocationRepository locationReporitory,
            ILocationValidator locationValidator,
            IAllServices allServices,
            IMapper mapper
            )
        {
            _locationReporitory = locationReporitory;
            _locationValidator = locationValidator;
            _allServices = allServices;
            _mapper = mapper;
        }

        public async Task<LocationResponseDTO> GetAllLocations()
        {
            LocationResponseDTO response = new()
            {
                Error = false,
                LocationDTOs = _mapper.Map<List<LocationDTO>>(await _locationReporitory.GetAllLocations())
            };
            if (response.LocationDTOs is { Count: 0 })
            {
                response.Error = true;
                response.Message = "Nao existe nehuma localizacao cadastrada";
                return response;
            }
            return response;
        }
        public virtual async Task<LocationResponseDTO> GetLocationById(int id)
        {
            LocationResponseDTO response = new();

            if (!_locationValidator.IdValidation(id))
            {
                response.Error = true;
                response.Message = "O ID é inválido";
                return response;
            }

            LocationDTO? location = _mapper.Map<LocationDTO>(await _locationReporitory.GetLocationById(id));
            if (location == null)
            {
                response.Error = true;
                response.Message = "Localizacao não encontrada para o Id: " + id;
                return response;
            }
            response.Error = false;
            response.LocationDTOs.Add(location);
            return response;
        }
        public async Task<LocationResponseDTO> DeleteLocation(int id)
        {
            LocationResponseDTO response = await GetLocationById(id);
            if (response.Error)
            {
                return response;
            }

            await _locationReporitory.DeleteLocation(id);
            response.Message = "Localização deletado";
            return response;
        }
        public async Task<LocationResponseDTO> CreateLocation(LocationRecord? locationNew)
        {
            LocationResponseDTO response = new();
            string prop = _locationValidator.FullValidation(locationNew);
            if (prop != "valid")
            {
                response.Error = true;
                response.Message = "A propriedade " + prop + " é inválida";
                return response;
            }

            response = await _allServices.GetLocationByName(locationNew?.Name);
            if (!response.Error)
            {
                response.Error = true;
                response.Message = "A localização " + locationNew?.Name + " já existe";
                return response;
            }

            try
            {
                LocationSchema location = _mapper.Map<LocationSchema>(locationNew);
                await _locationReporitory.CreateLocation(location);
                response.LocationDTOs.Add(_mapper.Map<LocationDTO>(location));
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                throw;
            }
            response.Error = false;
            response.Message = "";
            return response;
        }
        public async Task<LocationResponseDTO> UpdateLocation(LocationRecord locationNew)
        {
            LocationResponseDTO response = new();
            string prop = _locationValidator.FullValidation(locationNew);
            if (prop != "valid")
            {
                response.Error = true;
                response.Message = "A propriedade " + prop + " é inválida";
                return response;
            }
            LocationSchema? locationOld = await _locationReporitory.GetLocationById(locationNew.Id);
            if (locationOld == null)
            {
                return response;
            }
            
            try
            {
                locationOld.Name = locationNew.Name ?? locationOld.Name;
                locationOld.Type = locationNew.Type ?? locationOld.Type;
                locationOld.Dimension = locationNew.Dimension ?? locationOld.Dimension;
                locationOld = await _locationReporitory.UpdateLocation(locationOld);
                response.LocationDTOs.Add(_mapper.Map<LocationDTO>(locationOld));

            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                throw;
            }
            return response;
        }
    }
}