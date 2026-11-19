using Microsoft.EntityFrameworkCore;
using Production.Domain;
using Production.Domain.Enums;
using SharedKernel.Domain.Abstractions;

namespace Propagation.Application.PropagationBatches.Commands.EditRecord;

internal sealed class EditPropagationRecordCommandHandler(IPropagationDbContext context)
    : IRequestHandler<EditPropagationRecordCommand, string?>
{
    public async Task<string?> Handle(EditPropagationRecordCommand request, CancellationToken cancellationToken)
    {
        string? title = request.Title?.Trim();
        if (request.Operation is TimelineOperation.Create or TimelineOperation.Update &&
            (string.IsNullOrEmpty(title) || title.Length > 500 || request.Description?.Length > 2000 || !Enum.IsDefined((PropagationRecordType)request.Type)))
            return "عنوان، نوع و طول متن واردشده را بررسی کنید.";

        var stages = context.PropagationStages.Where(stage => stage.BatchId == request.BatchId);
        if (!await stages.AnyAsync(stage => stage.Id == request.StageId, cancellationToken))
            return "مرحله یافت نشد.";
        if (request.Operation == TimelineOperation.Create)
        {
            var activeId = await stages.Where(stage => stage.CompletedAt == null)
                .OrderBy(stage => stage.CreatedAt).ThenBy(stage => stage.Id)
                .Select(stage => (Guid?)stage.Id).FirstOrDefaultAsync(cancellationToken);
            if (activeId != request.StageId)
                return "گزارش جدید فقط در مرحله جاری ثبت می‌شود.";
            context.PropagationRecords.Add(new PropagationRecordEntity
            {
                StageId = request.StageId, Type = (PropagationRecordType)request.Type,
                Title = title!, Description = request.Description?.Trim()
            });
        }
        else
        {
            var record = await context.PropagationRecords.SingleOrDefaultAsync(item =>
                item.Id == request.RecordId && item.StageId == request.StageId, cancellationToken);
            if (record is null)
                return "گزارش یافت نشد.";
            if (request.Operation == TimelineOperation.Delete)
                context.PropagationRecords.Remove(record);
            else if (request.Operation == TimelineOperation.Update)
            {
                record.Type = (PropagationRecordType)request.Type;
                record.Title = title!;
                record.Description = request.Description?.Trim();
            }
            else
                return "عملیات نامعتبر است.";
        }
        await context.SaveChangeAsync(cancellationToken);
        return null;
    }
}
