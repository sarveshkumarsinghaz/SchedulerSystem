using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SchedulerSystem.Core.Entities;
using SchedulerSystem.Infrastructure.Data;

namespace SchedulerSystem.Infrastructure.Repositories
{
    public class ScheduleRunLogRepository
    {
        private readonly SchedulerDbContext _context;

        public ScheduleRunLogRepository(SchedulerDbContext context)
        {
            _context = context;
        }

        public async Task<ScheduleRunLog> CreateAsync(ScheduleRunLog log)
        {
            await _context.ScheduleRunLogs.AddAsync(log);
            await _context.SaveChangesAsync();
            return log;
        }

        public async Task<IEnumerable<ScheduleRunLog>> GetAllAsync()
        {
            return await _context.ScheduleRunLogs.ToListAsync();
        }

        public async Task<ScheduleRunLog> GetByIdAsync(int id)
        {
            return await _context.ScheduleRunLogs.FindAsync(id);
        }

        public async Task UpdateAsync(ScheduleRunLog log)
        {
            _context.ScheduleRunLogs.Update(log);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var log = await GetByIdAsync(id);
            if (log != null)
            {
                _context.ScheduleRunLogs.Remove(log);
                await _context.SaveChangesAsync();
            }
        }
    }
}