# Plant Management MVP – Entity Models

مدل اولیه موجودیت‌ها برای یک Modular Monolith با C# و EF Core.

این پروژه در مرحله MVP است و تمرکز فعلی آن روی ماژول‌های `Plant` و `Propagation` است. مستندات دامنه و راهنمای اجرا در [`docs/`](docs/README.md) قرار دارند.

## فرض‌های طراحی
- هدف: .NET 10 / EF Core با Nullable Reference Types فعال.
- هر پوشه متناظر با یک Database Schema است.
- ماژول‌های فعال Fluent API، DbContext و Migration مستقل دارند.
- کلید اصلی همه Entityها از نوع `Guid` است.
- زمان‌ها در مدل‌های فعلی به‌صورت Unix timestamp و از نوع `long` ذخیره می‌شوند.
- نام Schema در سطح Entity با `SchemaAttribute` تنظیم نشده؛ در Fluent API باید برای هر ماژول `ToTable(..., schema: "...")` تنظیم شود.
- برای وضعیت‌ها از Enum استفاده شده است؛ در صورت نیاز به مدیریت پویا از پنل، می‌توان آن‌ها را به Metadata Entity تبدیل کرد.
- FKهای بین Schemaها در یک دیتابیس قابل استفاده‌اند، اما هنگام استخراج ماژول‌ها باید به قراردادهای ماژولی تبدیل شوند.

## پوشه‌ها
- `Shared`: کلاس پایه و Enumهای مشترک
- `Metadata`: داده‌های مرجع و طبقه‌بندی
- `Catalog`: دانشنامه و تعریف مرجع گیاه
- `Plant`: نمونه‌های فیزیکی گیاه
- `Propagation`: Batchها، مراحل و رکوردهای تکثیر
- `Care`: برنامه‌ها، اجراها و مشاهدات
- `Facility`: محل‌ها و ساختار نگهداری
- `Inventory`: فعلاً خالی؛ عمداً به فاز بعد موکول شده است.

## نکات مدل
- `PlantDefinition` تعریف مرجع گونه/نوع گیاه است؛ `Plant` یک نمونه فیزیکی مستقل است.
- `Taxon` برای طبقه‌بندی علمی است؛ `Classification` برای دسته‌بندی‌های کاربردی مثل آپارتمانی، زینتی و گرمسیری.
- هر `PropagationBatch` یک `PlantId` اختیاری و مجموعه‌ای از مراحل دارد.
- رکوردها و اندازه‌گیری‌های مقدار به مراحل و Batchهای ماژول Propagation متصل می‌شوند.
- `PlantLocation` موقعیت جاری قابل انتخاب است و `PlantLocationHistory` جابه‌جایی‌ها را ثبت می‌کند.
- حذف آبشاری برای تاریخچه‌ها پیشنهاد نمی‌شود؛ سیاست DeleteBehavior باید در Fluent API مشخص شود.
- اعتبارسنجی‌هایی مثل جلوگیری از چرخه در Lineage، یکتایی PlantCode و معتبر بودن بازه Min/Max باید در لایه Application/Domain انجام شوند.

## Entityهای برنامه‌ریزی‌شده و فعال
- Shared: 1 کلاس پایه + Enumها
- Metadata: 10
- Catalog: 6
- Plant: 1 Entity فعال
- Propagation: 5 Entity فعال
- Care: 6
- Facility: 4
- Inventory: بدون Entity در MVP

## شروع کار
پیش‌نیاز اجرا، .NET 10 SDK و SQL Server LocalDB است. ابتدا `dotnet tool restore` و سپس `dotnet build PlantManagement.slnx` را اجرا کن. برای شروع API از `dotnet run --project src/Hosts/WebApi` استفاده کن؛ Migrationهای در انتظار هنگام Startup اعمال می‌شوند. جزئیات دامنه در [`docs/mvp-scope.md`](docs/mvp-scope.md) و دستورهای بررسی در [`docs/verification.md`](docs/verification.md) آمده است.
