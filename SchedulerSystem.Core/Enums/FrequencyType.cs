/// <summary>
/// Main frequency type for scheduling jobs.
/// If 'Periodic' is selected, use PeriodicFrequencyType for further selection.
/// </summary>
public enum FrequencyType
{
    Daily = 1,
    Periodic = 2,
    Manual = 3
}

/// <summary>
/// Extension of FrequencyType.Periodic. Only shown when 'Periodic' is selected in the first dropdown.
/// </summary>
public enum PeriodicFrequencyType
{
    Monthly = 4,
    Quarterly = 5,
    Annual = 6
}