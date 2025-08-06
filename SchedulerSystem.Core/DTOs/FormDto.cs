namespace SchedulerSystem.Core.DTOs
{
    public class FormDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Frequency { get; set; } // This can be an enum or string based on FrequencyType
        public string? PeriodicFrequency { get; set; } // Only set if Frequency == "Periodic"
    }
}