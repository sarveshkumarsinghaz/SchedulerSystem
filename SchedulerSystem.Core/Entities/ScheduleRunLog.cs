using System;

public class ScheduleRunLog
{
    public int Id { get; set; }
    public int ScheduleId { get; set; }
    public DateTime RunTime { get; set; }
    public string Status { get; set; }

    public virtual SchedulerSystem.Core.Entities.Schedule Schedule { get; set; }
}