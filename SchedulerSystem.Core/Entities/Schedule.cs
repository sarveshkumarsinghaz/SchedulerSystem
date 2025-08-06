using System;
namespace SchedulerSystem.Core.Entities
{
    public class Schedule
    {
        public int Id { get; set; }
        public int FormId { get; set; }
        public FrequencyType Frequency { get; set; }
        public PeriodicFrequencyType? PeriodicFrequency { get; set; } // Only set if Frequency == Periodic
        public DateTime LastRun { get; set; }

        public virtual SchedulerSystem.Core.Entities.Form Form { get; set; }
    }
}