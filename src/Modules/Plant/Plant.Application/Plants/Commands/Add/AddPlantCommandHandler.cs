using Plant.Application.Abstractions;
using Plant.Domain;
using SharedKernel.Domain.Abstractions;

namespace Plant.Application.Plants.Commands.Add;

internal sealed class AddPlantCommandHandler(
    IPlantDbContext context
    ) : IRequestHandler<AddPlantCommand, Result>
{
    public async Task<Result> Handle(AddPlantCommand request, CancellationToken cancellationToken)
    {
        var plant = PlantEntity.Create(
            name: request.Name,
            scientificName: request.ScientificName);

        await context.Plants.AddAsync(plant, cancellationToken: cancellationToken);
        await context.

        throw new NotImplementedException();
    }
}
