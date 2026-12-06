
namespace Plant.Application.Plants.Commands.Delete;

public sealed record DeletePlantCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}
