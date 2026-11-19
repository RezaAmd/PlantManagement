using Microsoft.AspNetCore.Mvc;
using Propagation.Application.PropagationBatches.Commands.EditRecord;
using Propagation.Application.PropagationBatches.Commands.EditStage;
using Plant.Application.Plants.Queries.GetPlantList;
using Propagation.Application.PropagationBatches.Commands.Add;
using Propagation.Application.PropagationBatches.Queries.GetPropagationBatch;
using Propagation.Application.PropagationBatches.Queries.PropagationBatchList;
using SharedKernel.Application.Mediator;

namespace WebApplicationMvc.Controllers;

public class PropagationController(IMediator mediator) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewBag.Plants = await mediator.Send(new GetPlantListQuery(), cancellationToken);
        return View(new AddPropagationBatchesCommand());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(AddPropagationBatchesCommand command, CancellationToken cancellationToken)
    {
        var plants = (await mediator.Send(new GetPlantListQuery(), cancellationToken)).ToList();
        if (!ModelState.IsValid || !Enum.IsDefined(command.Method) ||
            string.IsNullOrWhiteSpace(command.FirstStageTitle) || command.FirstStageTitle.Length > 200 ||
            command.Description?.Length > 2000 ||
            (command.PlantId.HasValue && !plants.Any(plant => plant.Id == command.PlantId)))
        {
            ViewBag.Error = "روش تکثیر، گیاه و طول متن‌های واردشده را بررسی کنید.";
        }
        else
        {
            command.FirstStageTitle = command.FirstStageTitle.Trim();
            var result = await mediator.Send(command, cancellationToken);
            if (result.IsSuccess)
                return RedirectToAction(nameof(Details), new { id = result.Data!.Id });

            ViewBag.Error = "ذخیره دسته تکثیر انجام نشد. لطفاً دوباره تلاش کنید.";
        }

        ViewBag.Plants = plants;
        return View(nameof(Index), command);
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        var batch = await mediator.Send(new GetPropagationBatchQuery(id), cancellationToken);
        return batch is null ? NotFound() : View(batch);
    }

    [HttpGet]
    public async Task<IActionResult> ListData(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PropagationBatchListQuery(), cancellationToken);
        return Json(result);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditStage(EditPropagationStageCommand command, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return BadRequest("اطلاعات مرحله نامعتبر است.");
        var error = await mediator.Send(command, cancellationToken);
        return error is null ? NoContent() : BadRequest(error);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditRecord(EditPropagationRecordCommand command, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return BadRequest("اطلاعات گزارش نامعتبر است.");
        var error = await mediator.Send(command, cancellationToken);
        return error is null ? NoContent() : BadRequest(error);
    }
}
