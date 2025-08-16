using RickAndMortyDomain.Location;

namespace RickAndMortyData.Interfaces
{
    public interface ILocationRepository
    {
        public Task<List<LocationSchema>> GetAllLocations();
        public Task<LocationSchema?> GetLocationById(int id);
        public Task<LocationSchema?> GetLocationByName(string? name);
        public Task<LocationSchema> CreateLocation(LocationSchema location);
        public Task<LocationSchema?> DeleteLocation(int id);
        public Task<LocationSchema> UpdateLocation(LocationSchema locationNew);
    }
}
