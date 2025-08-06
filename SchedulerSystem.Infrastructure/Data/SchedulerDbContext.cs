using Microsoft.EntityFrameworkCore;
using SchedulerSystem.Core.Entities;

namespace SchedulerSystem.Infrastructure.Data
{
    public class SchedulerDbContext : DbContext
    {
        public SchedulerDbContext(DbContextOptions<SchedulerDbContext> options) : base(options)
        {
        }

        public DbSet<Form> Forms { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<ScheduleRunLog> ScheduleRunLogs { get; set; }
        public DbSet<LastRunTracker> LastRunTrackers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Additional model configuration can be done here
            modelBuilder.Entity<Schedule>()
                .Property(s => s.PeriodicFrequency)
                .HasConversion<string>()
                .IsRequired(false);

            modelBuilder.Entity<Form>()
                .Property(f => f.PeriodicFrequency)
                .HasConversion<string>()
                .IsRequired(false);
        }
    }
}