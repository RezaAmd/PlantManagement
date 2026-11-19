namespace SharedKernel.Domain;

/// <summary>
/// کلاس پایه تمام موجودیت‌ها.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
}
