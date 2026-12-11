using JAT.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JAT.API.Infrastructure.Persistence.Configurations
{
    public class TagConfiguration : IEntityTypeConfiguration<Tag>
    {
        public void Configure(EntityTypeBuilder<Tag> builder)
        {
            builder.Property(t => t.UserId)
                .IsRequired();

            builder.HasIndex(t => t.UserId);

            builder.HasIndex(a => new { a.UserId, a.Name }).IsUnique();

            builder.Property(t => t.Name)
                .HasMaxLength(50);
        }
    }
}
