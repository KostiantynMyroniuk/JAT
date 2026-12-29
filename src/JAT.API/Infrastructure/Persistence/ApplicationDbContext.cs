using JAT.API.Common.Abstractions;
using JAT.API.Domain.Entities;
using JAT.API.Infrastructure.Messaging.Outbox.Tables;
using Microsoft.EntityFrameworkCore;

namespace JAT.API.Infrastructure.Persistence
{
    public class ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ICurrentUserService user) : DbContext(options)
    {
        private Guid CurrentUserId => user.UserId;

        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<Interview> Interviews { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<ResumeFile> ResumeFiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("jat");
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            modelBuilder.AddOutboxEntities();

            modelBuilder.Entity<JobApplication>().HasQueryFilter(a => a.UserId == CurrentUserId);
            modelBuilder.Entity<Tag>().HasQueryFilter(a => a.UserId == CurrentUserId);
            modelBuilder.Entity<ResumeFile>().HasQueryFilter(a => a.UserId == CurrentUserId);

            modelBuilder.Entity<Interview>().HasQueryFilter(i => i.JobApplication.UserId == CurrentUserId);
            modelBuilder.Entity<Contact>().HasQueryFilter(i => i.JobApplication.UserId == CurrentUserId);
        }
    }
}
