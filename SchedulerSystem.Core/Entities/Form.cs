namespace SchedulerSystem.Core.Entities
{
    public class Form
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public FrequencyType Frequency { get; set; }
        public PeriodicFrequencyType? PeriodicFrequency { get; set; } // Only set if Frequency == Periodic
    }
}