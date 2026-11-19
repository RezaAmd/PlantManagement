using Microsoft.EntityFrameworkCore;
using Production.Domain;
using SharedKernel.Domain.Abstractions;

namespace Propagation.Application.PropagationBatches.Commands.EditStage;

internal sealed class EditPropagationStageCommandHandler(IPropagationDbContext context)
    : IRequestHandler<EditPropagationStageCommand, string?>
{
    public async Task<string?> Handle(EditPropagationStageCommand request, CancellationToken cancellationToken)
    {
        string? title = request.Title?.Trim();
        if (request.Operation is TimelineOperation.Create or TimelineOperation.Update &&
            (string.IsNullOrEmpty(title) || title.Length > 200 || request.Description?.Length > 2000))
            return "عنوان، نوع و طول متن واردشده را بررسی کنید.";

        var stages = context.PropagationStages.Where(stage => stage.BatchId == request.BatchId);
        if (request.Operation == TimelineOperation.Create)
        {
            if (!await context.PropagationBatches.AnyAsync(batch => batch.Id == request.BatchId, cancellationToken))
                return "دسته تکثیر یافت نشد.";
            var stage = PropagationStageEntity.Create(title!);
            stage.BatchId = request.BatchId;
            stage.Description = request.Description?.Trim();
            context.PropagationStages.Add(stage);
        }
        else
        {
            var stage = await stages.SingleOrDefaultAsync(stage => stage.Id == request.StageId, cancellationToken);
            if (stage is null)
                return "مرحله یافت نشد.";

            switch (request.Operation)
            {
                case TimelineOperation.Update:
                    stage.Title = title!;
                    stage.Description = request.Description?.Trim();
                    break;
                case TimelineOperation.Complete:
                    var activeId = await stages.Where(item => item.CompletedAt == null)
                        .OrderBy(item => item.CreatedAt).ThenBy(item => item.Id)
                        .Select(item => (Guid?)item.Id).FirstOrDefaultAsync(cancellationToken);
                    if (activeId != stage.Id)
                        return "فقط مرحله جاری را می‌توان پایان داد.";
                    stage.CompletedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                    break;
                case TimelineOperation.Delete:
                    if (!await stages.AnyAsync(item => item.Id != stage.Id, cancellationToken))
                        return "دسته تکثیر باید دست‌کم یک مرحله داشته باشد.";
                    if (await context.PropagationQuantityRecords.AnyAsync(item => item.StageId == stage.Id, cancellationToken))
                        return "این مرحله سابقه تغییر تعداد دارد و قابل حذف نیست.";
                    context.PropagationStages.Remove(stage);
                    break;
                default:
                    return "عملیات نامعتبر است.";
            }
        }
        await context.SaveChangeAsync(cancellationToken);
        return null;
    }
}
