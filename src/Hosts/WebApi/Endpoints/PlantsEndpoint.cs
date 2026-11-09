using Plant.Application.Plants.Commands.Add;

namespace WebApi.Endpoints;

public static class PlantsEndpoint
{
    public static void MapPlantsEndpoint(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("v1/plants")
            .WithTags("Plants");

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
