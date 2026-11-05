# Plant Management MVP – Entity Models

مدل اولیه موجودیت‌ها برای یک Modular Monolith با C# و EF Core.

## فرض‌های طراحی
- هدف: .NET 10 / EF Core با Nullable Reference Types فعال.
- هر پوشه متناظر با یک Database Schema است.
- کلاس‌ها فقط Entity Model هستند؛ Fluent API، DbContext و Migration عمداً اضافه نشده‌اند.
- کلید اصلی همه Entityها از نوع `Guid` است.
- زمان‌ها به‌صورت `DateTimeOffset` ذخیره می‌شوند.
- نام Schema در سطح Entity با `SchemaAttribute` تنظیم نشده؛ در Fluent API باید برای هر ماژول `ToTable(..., schema: "...")` تنظیم شود.
- برای وضعیت‌ها از Enum استفاده شده است؛ در صورت نیاز به مدیریت پویا از پنل، می‌توان آن‌ها را به Metadata Entity تبدیل کرد.
- FKهای بین Schemaها در یک دیتابیس قابل استفاده‌اند، اما هنگام استخراج ماژول‌ها باید به قراردادهای ماژولی تبدیل شوند.

## پوشه‌ها
- `Shared`: کلاس پایه و Enumهای مشترک
- `Metadata`: داده‌های مرجع و طبقه‌بندی
- `Catalog`: دانشنامه و تعریف مرجع گیاه
- `Plant`: نمونه‌های فیزیکی گیاه
- `Production`: رویدادهای تکثیر و خروجی‌ها
- `Care`: برنامه‌ها، اجراها و مشاهدات
- `Facility`: محل‌ها و ساختار نگهداری
- `Inventory`: فعلاً خالی؛ عمداً به فاز بعد موکول شده است.

## نکات مدل
- `PlantDefinition` تعریف مرجع گونه/نوع گیاه است؛ `Plant` یک نمونه فیزیکی مستقل است.
- `Taxon` برای طبقه‌بندی علمی است؛ `Classification` برای دسته‌بندی‌های کاربردی مثل آپارتمانی، زینتی و گرمسیری.
- `PlantPropagationEvent` والدها و خروجی‌های متعدد دارد.
- برای تکثیر، خروجی‌ها در MVP به `Plant` متصل‌اند؛ مدل Batch در فاز بعد اضافه می‌شود.
- `PlantLocation` موقعیت جاری قابل انتخاب است و `PlantLocationHistory` جابه‌جایی‌ها را ثبت می‌کند.
- حذف آبشاری برای تاریخچه‌ها پیشنهاد نمی‌شود؛ سیاست DeleteBehavior باید در Fluent API مشخص شود.
- اعتبارسنجی‌هایی مثل جلوگیری از چرخه در Lineage، یکتایی PlantCode و معتبر بودن بازه Min/Max باید در لایه Application/Domain انجام شوند.

## تعداد Entityها
- Shared: 1 کلاس پایه + Enumها
- Metadata: 10
- Catalog: 6
- Plant: 4
- Production: 3
- Care: 6
- Facility: 4
- Inventory: بدون Entity در MVP

## شروع کار
برای هر ماژول یک DbContext یا حداقل یک مجموعه IEntityTypeConfiguration مستقل بساز و نام Schema را در `ToTable` تعیین کن. این فایل‌ها عمداً به EF Core وابستگی ندارند.
