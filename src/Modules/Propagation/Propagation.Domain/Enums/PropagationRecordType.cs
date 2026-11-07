namespace Production.Domain.Enums;

public enum PropagationRecordType : byte
{
    /// <summary>
    /// فعالیت انجام‌شده
    /// </summary>
    Activity = 5,

    /// <summary>
    /// مشاهده
    /// </summary>
    Observation = 10,

    /// <summary>
    /// آزمایش
    /// </summary>
    Experiment = 15,

    /// <summary>
    /// نتیجه
    /// </summary>
    Result = 20,

    /// <summary>
    /// یادداشت
    /// </summary>
    Note = 25
}
