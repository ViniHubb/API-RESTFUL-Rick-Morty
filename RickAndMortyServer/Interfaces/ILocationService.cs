using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.ExternalApi;
using RickAndMortyDomain.Records;

namespace RickAndMortyService.Interfaces
{
    public interface ILocationService
    {
        public Task<LocationResponseDTO> GetAllLocations();
        public Task<LocationResponseDTO> GetLocationById(int id);
        public Task<LocationResponseDTO> CreateLocation(LocationRecord? locationNew);
        public Task<LocationResponseDTO> DeleteLocation(int id);
        public Task<LocationResponseDTO> UpdateLocation(LocationRecord locationNew);
    }
}
