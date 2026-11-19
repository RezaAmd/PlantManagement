namespace Production.Domain.Enums;

public enum PropagationRecordType : byte
{
    /// <summary>
    /// Performed activity record
    /// </summary>
    Activity = 5,

    /// <summary>
    /// Observation record
    /// </summary>
    Observation = 10,

    /// <summary>
    /// Experiment record
    /// </summary>
    Experiment = 15,

    /// <summary>
    /// Result record
    /// </summary>
    Result = 20,

    /// <summary>
    /// General note or comment
    /// </summary>
    Note = 25
}

