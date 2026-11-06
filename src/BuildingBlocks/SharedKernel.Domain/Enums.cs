namespace SharedKernel.Domain;

public enum ObservationSeverity
{
    Unknown = 0,
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

public enum PropagationEventStatus
{
    Planned = 1,
    InProgress = 2,
    Completed = 3,
    Failed = 4,
    Cancelled = 5
}

public enum MediaKind
{
    Image = 1,
    Video = 2,
    Document = 3
}
