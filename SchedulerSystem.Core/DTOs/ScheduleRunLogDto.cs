using System;
namespace SchedulerSystem.Core.DTOs
{
    public class ScheduleRunLogDto
    {
        public int Id { get; set; }
        public int ScheduleId { get; set; }
        public DateTime RunTime { get; set; }
        public string Status { get; set; }
    }
}