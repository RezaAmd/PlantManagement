namespace Production.Domain.Enums;

public enum PropagationQuantityRecordType : byte
{
    /// <summary>
    /// تعداد اولیه
    /// </summary>
    Initial = 1,
    
    /// <summary>
    /// اضافه‌شدن به جمعیت
    /// </summary>
    Added = 2,

    /// <summary>
    /// کاهش تعداد
    /// </summary>
    Decreased = 3,

    /// <summary>
    /// تلفات طبیعی
    /// </summary>
    NaturalLoss = 4,

    /// <summary>
    /// حذف عمدی
    /// </summary>
    Removed = 5,

    /// <summary>
    /// ورود از فرآیند دیگر
    /// </summary>
    TransferredIn = 6,

    /// <summary>
    /// خروج به فرآیند دیگر
    /// </summary>
    TransferredOut = 7,

    /// <summary>
    /// اصلاح تعداد
    /// </summary>
    Adjustment = 8
}
