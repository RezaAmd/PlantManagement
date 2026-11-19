namespace Production.Domain.Enums;

public enum PropagationQuantityRecordType : byte
{
    /// <summary>
    /// Initial quantity
    /// </summary>
    Initial = 1,

    /// <summary>
    /// Quantity added to the population
    /// </summary>
    Added = 2,

    /// <summary>
    /// Quantity decreased
    /// </summary>
    Decreased = 3,

    /// <summary>
    /// Natural loss or mortality
    /// </summary>
    NaturalLoss = 4,

    /// <summary>
    /// Intentional removal
    /// </summary>
    Removed = 5,

    /// <summary>
    /// Transferred in from another process or batch
    /// </summary>
    TransferredIn = 6,

    /// <summary>
    /// Transferred out to another process or batch
    /// </summary>
    TransferredOut = 7,

    /// <summary>
    /// Manual quantity correction or adjustment
    /// </summary>
    Adjustment = 8
}
