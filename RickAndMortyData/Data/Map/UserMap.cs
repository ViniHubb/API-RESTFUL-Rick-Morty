using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using RickAndMortyDomain.User;

namespace RickAndMortyData.Data.Map
{
    internal class UserMap : IEntityTypeConfiguration<UserSchema>
    {
        public void Configure(EntityTypeBuilder<UserSchema> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(255);
            builder.Property(x => x.Password).IsRequired().HasMaxLength(255);
            builder.Property(x => x.Role).IsRequired().HasMaxLength(255);
            builder.Property(x => x.UserKey).IsRequired(false).HasMaxLength(255);
            builder.Property(x => x.ExpirationDate).IsRequired().HasMaxLength(255);
        }
    }
}