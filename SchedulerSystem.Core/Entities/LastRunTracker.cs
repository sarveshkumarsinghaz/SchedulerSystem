using System;
namespace SchedulerSystem.Core.Entities
{
    public class LastRunTracker
{
    public int Id { get; set; }
    public int ScheduleId { get; set; }
    public DateTime LastRunTime { get; set; }
    public string Status { get; set; }

    public virtual Schedule Schedule { get; set; }
}
}