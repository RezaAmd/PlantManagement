using Plant.Application.Plants.Commands.Add;
using Plant.Application.Plants.Commands.AddObservation;
using Plant.Application.Plants.Commands.Delete;
using Plant.Application.Plants.Commands.DeleteObservation;
using Plant.Application.Plants.Commands.UpdateObservation;
using Plant.Application.Plants.Queries.GetPlantList;
using Plant.Application.Plants.Queries.GetPlantObservationList;

namespace WebApplicationMvc.Controllers;

public class PlantController(IMediator mediator) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var plants = await mediator.Send(new GetPlantListQuery(), cancellationToken);
        return View(plants.ToList());
    }
    [HttpGet]
    public async Task<IActionResult> Observations(Guid id, CancellationToken cancellationToken)
    {
        var plants = await mediator.Send(new GetPlantListQuery(), cancellationToken);
        var plant = plants.FirstOrDefault(plant => plant.Id == id);
        return plant is null ? NotFound() : View(plant);
    }

    #region Json
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(AddPlantCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);

        return Ok(new
        {
            result.IsSuccess,
            Messages = result.Messages ?? []
        });
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleteResult = await mediator.Send(new DeletePlantCommand
        {
            Id = id
        }, cancellationToken);

        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> ObservationList(Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return BadRequest();

        var observations = await mediator.Send(
            new GetPlantObservationListQuery { PlantId = id }, cancellationToken);
        return Json(observations);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddObservation(
        [FromRoute] Guid id, [FromForm] AddPlantObservationCommand command, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || id == Guid.Empty)
            return BadRequest(new { Messages = new[] { "اطلاعات واردشده معتبر نیست." } });

        var note = command.Note?.Trim() ?? string.Empty;
        var unit = command.Unit?.Trim();
        if (note.Length is 0 or > 1000 || unit?.Length > 50)
            return BadRequest(new { Messages = new[] { "متن مشاهده باید بین ۱ تا ۱۰۰۰ نویسه و واحد حداکثر ۵۰ نویسه باشد." } });

        if (command.Value is decimal value &&
            (value is > 99999999999999.9999m or < -99999999999999.9999m || decimal.Round(value, 4) != value))
            return BadRequest(new { Messages = new[] { "مقدار باید حداکثر ۱۴ رقم صحیح و ۴ رقم اعشار داشته باشد." } });

        var result = await mediator.Send(new AddPlantObservationCommand
        {
            PlantId = id,
            Note = note,
            Value = command.Value,
            Unit = command.Value.HasValue ? unit : null
        }, cancellationToken);
        var payload = new { result.IsSuccess, Messages = result.Messages ?? [] };
        return result.IsSuccess ? Ok(payload) : BadRequest(payload);
    }

    [HttpPut]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateObservation(
        [FromForm] UpdatePlantObservationCommand command, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || command.Id == Guid.Empty)
            return BadRequest(new { Messages = new[] { "اطلاعات واردشده معتبر نیست." } });

        var note = command.Note?.Trim() ?? string.Empty;
        var unit = command.Unit?.Trim();
        if (note.Length is 0 or > 1000 || unit?.Length > 50)
            return BadRequest(new { Messages = new[] { "متن مشاهده باید بین ۱ تا ۱۰۰۰ نویسه و واحد حداکثر ۵۰ نویسه باشد." } });

        if (command.Value is decimal value &&
            (value is > 99999999999999.9999m or < -99999999999999.9999m || decimal.Round(value, 4) != value))
            return BadRequest(new { Messages = new[] { "مقدار باید حداکثر ۱۴ رقم صحیح و ۴ رقم اعشار داشته باشد." } });

        var result = await mediator.Send(new UpdatePlantObservationCommand
        {
            Id = command.Id,
            Note = note,
            Value = command.Value,
            Unit = command.Value.HasValue ? unit : null,
            ObservedAt = command.ObservedAt
        }, cancellationToken);

        var payload = new { result.IsSuccess, Messages = result.Messages ?? [] };
        return result.IsSuccess ? Ok(payload) : BadRequest(payload);
    }

    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteObservation(Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
            return BadRequest(new { Messages = new[] { "اطلاعات واردشده معتبر نیست." } });

        var result = await mediator.Send(new DeletePlantObservationCommand
        {
            Id = id
        }, cancellationToken);

        var payload = new { result.IsSuccess, Messages = result.Messages ?? [] };
        return result.IsSuccess ? Ok(payload) : BadRequest(payload);
    }
    #endregion
}
