using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SchedulerSystem.Infrastructure.Data
{
    public class SchedulerDbContextFactory : IDesignTimeDbContextFactory<SchedulerDbContext>
    {
        public SchedulerDbContext CreateDbContext(string[] args = null)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SchedulerDbContext>();
            optionsBuilder.UseSqlServer("Server=sqlserver;Database=SchedulerDb;User=sa;Password=Your_password123;TrustServerCertificate=True;");

            return new SchedulerDbContext(optionsBuilder.Options);
        }
    }
}