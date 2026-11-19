namespace WebApi.Models.PropagationBatches;

public record AddPropagationStageInputModel
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}
