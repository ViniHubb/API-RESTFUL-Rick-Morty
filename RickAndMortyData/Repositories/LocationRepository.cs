using Microsoft.EntityFrameworkCore;
using RickAndMortyData.Data;
using RickAndMortyData.Interfaces;
using RickAndMortyDomain.Location;

namespace RickAndMortyData.Repositories
{
    public class LocationRepository(RickAndMortyDBContext rickAndMoryDBContext) : ILocationRepository
    {
        public async Task<List<LocationSchema>> GetAllLocations()
        {
            List<LocationSchema> locations = await rickAndMoryDBContext.Locations.Include(loc => loc.Residents).ToListAsync();
            return locations;
        }
        public Task<LocationSchema?> GetLocationById(int id)
        {
            return rickAndMoryDBContext.Locations.AsNoTracking().Include(loc => loc.Residents).FirstOrDefaultAsync(x => x.Id == id);
        }
        public Task<LocationSchema?> GetLocationByName(string? name)
        {
            return rickAndMoryDBContext.Locations.AsNoTracking().Include(loc => loc.Residents).FirstOrDefaultAsync(x => x.Name == name);
        }
        public async Task<LocationSchema?> DeleteLocation(int id)
        {
            LocationSchema? location = await GetLocationById(id);
            if (location != null)
            {
                rickAndMoryDBContext.Locations.Remove(location);
                await rickAndMoryDBContext.SaveChangesAsync();
            }
            return location;
        }
        public async Task<LocationSchema> CreateLocation(LocationSchema location)
        {
            await rickAndMoryDBContext.Locations.AddAsync(location);
            await rickAndMoryDBContext.SaveChangesAsync();
            return location;
        }
        public async Task<LocationSchema> UpdateLocation(LocationSchema locationNew)
        {

            rickAndMoryDBContext.Update(locationNew);
            await rickAndMoryDBContext.SaveChangesAsync();
            return locationNew;
        }
    }
}