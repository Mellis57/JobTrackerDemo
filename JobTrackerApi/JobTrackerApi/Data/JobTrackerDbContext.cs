using JobTrackerApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobTrackerApi.Data
{
    public class JobTrackerDbContext : DbContext
    {
        public JobTrackerDbContext(DbContextOptions<JobTrackerDbContext> options) : base(options)
        {
        }

        public DbSet<JobApplication> JobApplications => Set<JobApplication>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<JobApplication>(entity =>
            {
                entity.ToTable("JobApplication");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Company).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Role).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(100);
                entity.Property(e => e.AppliedDate).IsRequired();

                entity.Property(e => e.Notes).HasMaxLength(4000);
                entity.Property(e => e.Url).HasMaxLength(2048);
            });
        }
    }
}


