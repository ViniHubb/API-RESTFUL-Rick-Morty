using Microsoft.EntityFrameworkCore;
using RickAndMortyData.Data.Map;
using RickAndMortyDomain.Character;
using RickAndMortyDomain.Location;
using RickAndMortyDomain.User;

namespace RickAndMortyData.Data
{
    public class RickAndMortyDBContext(DbContextOptions<RickAndMortyDBContext> options) : DbContext(options)
    {
        public DbSet<LocationSchema> Locations { get; set; }
        public DbSet<CharacterSchema> Characters { get; set; }
        public DbSet<UserSchema> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBulider)
        {
            modelBulider.ApplyConfiguration(new LocationMap());
            modelBulider.ApplyConfiguration(new CharacterMap());
            modelBulider.ApplyConfiguration(new UserMap());
            base.OnModelCreating(modelBulider);
        }
    }
}
