using Microsoft.AspNetCore.Mvc;
using Plant.Application.Plants.Commands.Add;
using Plant.Application.Plants.Queries.GetPlantList;
using SharedKernel.Application.Mediator;

namespace WebApplicationMvc.Controllers;

public class PlantController(IMediator mediator) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var plants = await mediator.Send(new GetPlantListQuery(), cancellationToken);
        return View(plants.ToList());
    }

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
}
