namespace Media.Contract.Enums;

public enum MediaStatus
{
    Pending = 1,     // منتظر شروع پردازش
    Processing = 2,  // در حال پردازش
    Ready = 3,       // آماده استفاده
    Failed = 4,      // پردازش ناموفق
    Deleted = 5      // حذف‌شده
}
