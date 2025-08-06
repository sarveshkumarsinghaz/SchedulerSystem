using System;

namespace SchedulerSystem.Core.DTOs
{
    public class ScheduleDto
    {
        public int Id { get; set; }
        public int FormId { get; set; }
        public string Frequency { get; set; }
        public string? PeriodicFrequency { get; set; } // Only set if Frequency == "Periodic"
        public DateTime LastRun { get; set; }
    }
}