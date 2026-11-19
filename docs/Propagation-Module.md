# Propagation-Module logics

This is only for specific topics on producing and propagating new plants with a variety of 'propagation methods' until they reach maturity and maturity, after which they can be added to the plants section.
Recording observations, status, activity and number control in the 'stage' timeline are important parts of this module.

## PropagationBatch
The parents (plant) are given a start date and some of `PropagationStageEntity` along their path on a timeline (stages cannot be parallel), and the `PropagationRecordEntity` under these stages.
During definition, the initial quantity is specified (PropagationQuantityRecord).

## PropagationStage

Defining "stages" is important for the propagation process. User can assign a custom title to each stage, and all recorded entries must be logged under the relevant stage. Stages follow a linear progression and include a `CompletedAt` timestamp. By calculating the interval between the `CompletedAt` dates of consecutive stages, one can determine the duration of each stage.
Within each stage, users can log reports and observations, record activities (such as irrigation, fertilization, and repotting), and document experiments (for instance, if 500 seeds are being cultivated, some seeds or cuttings might be removed from the soil for experimental purposes—a process in which they are consumed or destroyed).

## PropagationRecord
Record types are categorized as follows:
```
public enum PropagationRecordType : byte
{
    Activity = 5,
    Observation = 10,
    Experiment = 15,
    Result = 20,
    Note = 25
}
```

- when defining PropagationBatch, the title of the first stage must also be specified so that the first stage can be created.
- The oldest stage that does not have an end date is considered the active and current stage, and everything we record is considered a subset of that stage.

## PropagationQuantityRecord
It is used to control the quantity of inventory during the replication process, and this relates to the `Stage`.
It includes the following types:
```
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
```
