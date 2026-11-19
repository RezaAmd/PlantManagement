namespace Production.Domain.Enums;

/// Represents the overall status of a plant propagation batch, regardless of the propagation method used.
/// </summary>
public enum PropagationBatchStatus : byte
{
    /// <summary>
    /// The propagation batch is planned but has not started yet.
    /// </summary>
    Planned = 5,

    /// <summary>
    /// The propagation batch is currently in progress.
    /// </summary>
    InProgress = 10,

    /// <summary>
    /// The propagation batch has been completed successfully.
    /// </summary>
    Completed = 15,

    /// <summary>
    /// The propagation batch has failed and cannot proceed as planned.
    /// </summary>
    Failed = 20,

    /// <summary>
    /// The propagation batch was cancelled before completion.
    /// </summary>
    Cancelled = 25
}

