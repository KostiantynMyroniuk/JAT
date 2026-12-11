using JAT.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JAT.API.Infrastructure.Persistence.Configurations
{
    public class ResumeFileConfiguration : IEntityTypeConfiguration<ResumeFile>
    {
        public void Configure(EntityTypeBuilder<ResumeFile> builder)
        {
            builder.Property(f => f.Id).ValueGeneratedNever();

            builder.Property(f => f.UserId)
                .IsRequired();

            builder.HasIndex(f => f.UserId);

            builder.Property(f => f.OriginalName)
                .IsRequired()
                .HasMaxLength(255);

            builder.HasIndex(f => f.StorageName).IsUnique();

            builder.Property(f => f.StorageName)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(f => f.ContentType)
                .IsRequired()
                .HasMaxLength(100);

            builder
                .HasOne(f => f.JobApplication)
                .WithOne(a => a.ResumeFile)
                .HasForeignKey<ResumeFile>(f => f.JobApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
