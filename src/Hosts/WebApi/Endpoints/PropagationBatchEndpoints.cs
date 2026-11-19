using Propagation.Application.PropagationBatches.Commands.Add;
using Propagation.Application.PropagationBatches.Commands.AddStage;
using Propagation.Application.PropagationBatches.Queries.PropagationBatchList;
using WebApi.Models.PropagationBatches;

namespace WebApi.Endpoints
{
    public static class PropagationBatchEndpoints
    {
        public static void MapPropagationBatchEndpoints(this IEndpointRouteBuilder builder)
        {
            var group = builder.MapGroup("v1/propagation-batches")
                .WithTags("Propagation Batches");

            group.MapGet("",
                async (IMediator mediator,
                CancellationToken cancellationToken) =>
                {
                    var result = await mediator.Send(new PropagationBatchListQuery(), cancellationToken);

                    return Results.Ok(result);
                });

            group.MapPost("",
                async (AddPropagationBatchesCommand command,
                IMediator mediator,
                CancellationToken cancellationToken) =>
                {
                    var result = await mediator.Send(command, cancellationToken);

                    return Results.Ok(result);
                });

            #region Stages
            group.MapPost("{batchId}/stages",
                async (Guid batchId,
                AddPropagationStageInputModel model,
                IMediator mediator,
                CancellationToken cancellationToken) =>
                {
                    AddPropagationStageCommand command = new()
                    {
                        BatchId = batchId,
                        Title = model.Title,
                        Description = model.Description
                    };

                    var result = await mediator.Send(command, cancellationToken);
                    return Results.Ok(result);
                });
            #endregion
        }
    }
}
