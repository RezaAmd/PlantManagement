using Plant.Domain;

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

        plant.Description = request.Description;

        await context.Plants.AddAsync(plant, cancellationToken: cancellationToken);
        return await context.SaveChangeAsync(cancellationToken);
    }
}
