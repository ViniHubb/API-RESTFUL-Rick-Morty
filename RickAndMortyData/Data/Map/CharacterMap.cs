using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RickAndMortyDomain.Character;

namespace RickAndMortyData.Data.Map
{
    internal class CharacterMap : IEntityTypeConfiguration<CharacterSchema>
    {
        public void Configure(EntityTypeBuilder<CharacterSchema> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(255);
            builder.Property(x => x.Status).IsRequired().HasMaxLength(255);
            builder.Property(x => x.Species).IsRequired().HasMaxLength(255);
            builder.Property(x => x.Type).HasMaxLength(255);
            builder.Property(x => x.Gender).IsRequired().HasMaxLength(255);
            builder.Property(x => x.Image).IsRequired().HasMaxLength(255);
            builder.HasOne(c => c.Location).WithMany(l => l.Residents).HasForeignKey(c => c.LocationId).IsRequired(false);
        }
    }
}