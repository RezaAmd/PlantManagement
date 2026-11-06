namespace Production.Domain.Enums;

public enum PropagationBatchStatus : byte
{
    Planned = 5,
    InProgress = 10,
    Completed = 15,
    Failed = 20,
    Cancelled = 25
}
