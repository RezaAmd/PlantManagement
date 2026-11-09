using Plant.Application.Plants.Commands.Add;
using Plant.Application.Plants.Queries.GetPlantList;
using Plant.Contract.Plants.Models;

namespace WebApi.Endpoints;

public static class PlantsEndpoint
{
    public static void MapPlantsEndpoint(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("v1/plants")
            .WithTags("Plants");

        group.MapGet("",
            async (IMediator mediator,
            CancellationToken cancellationToken) =>
            {
                return Results.Ok(await mediator.Send(new GetPlantListQuery(), cancellationToken));
            }).Produces<IEnumerable<PlantDto>>();

        group.MapPost("",
            async(AddPlantCommand command,
            IMediator mediator,
            CancellationToken cancellationToken) =>
            {
                var result = await mediator.Send(command, cancellationToken);

                return Results.Ok(result);
            }).Produces<Result>();
    }
}
