namespace Metadata.Domain;

/// <summary>
/// پارامتر محیطی قابل ثبت در نیازهای نگهداری؛ مانند دما، رطوبت و نور.
/// </summary>
public class EnvironmentalParameterEntity : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? DefaultUnit { get; set; }
    public string? Description { get; set; }
}
