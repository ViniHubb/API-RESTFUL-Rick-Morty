using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RickAndMortyDomain.Location;

namespace RickAndMortyData.Data.Map
{
    public class LocationMap : IEntityTypeConfiguration<LocationSchema>
    {
        public void Configure(EntityTypeBuilder<LocationSchema> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(255);
            builder.Property(x => x.Type).IsRequired().HasMaxLength(255);
            builder.Property(x => x.Dimension).IsRequired().HasMaxLength(255);
            builder.HasMany(l => l.Residents).WithOne(c => c.Location).HasForeignKey(c => c.LocationId).IsRequired(false); //.OnDelete(DeleteBehavior.Cascade)
        }
    }
}