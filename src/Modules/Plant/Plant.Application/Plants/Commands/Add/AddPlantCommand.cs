using SharedKernel.Domain.Primitives;

namespace Plant.Application.Plants.Commands.Add;

public sealed record AddPlantCommand : IRequest<Result>
{
    public string Name { get; set; } = string.Empty;
    public string ScientificName { get; set; } = string.Empty;
    public string? Description { get; set; }
}
