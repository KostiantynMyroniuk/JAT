using JAT.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JAT.API.Infrastructure.Persistence.Configurations
{
    public class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
    {
        public void Configure(EntityTypeBuilder<JobApplication> builder)
        {
            builder
                .HasMany(a => a.Interviews)
                .WithOne(i => i.JobApplication)
                .HasForeignKey(i => i.JobApplicationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(a => a.Contact)
                .WithOne(c => c.JobApplication)
                .HasForeignKey<Contact>(c => c.JobApplicationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(a => a.UserId)
                .IsRequired();

            builder.HasIndex(a => a.UserId);

            builder
                .HasMany(a => a.Tags)
                .WithMany();

            builder.Property(a => a.Title)
                .HasMaxLength(100);

            builder.Property(a => a.Url)
                .HasMaxLength(200);

            builder.Property(a => a.Notes)
                .HasMaxLength(2000);

            builder.HasIndex(a => a.Status);

            builder.Property(a => a.Status)
                .HasConversion<string>();

            builder.Property(a => a.SalaryMin)
                .HasPrecision(18, 2);

            builder.Property(a => a.SalaryMax)
                .HasPrecision(18, 2);
        }
    }
}
