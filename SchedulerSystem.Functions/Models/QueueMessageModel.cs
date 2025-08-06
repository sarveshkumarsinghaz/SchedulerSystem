using System;

public class QueueMessageModel
{
    public int ScheduleId { get; set; }
    public DateTime TriggeredAt { get; set; }
    public string Status { get; set; }
}