using Microsoft.AspNetCore.Mvc;
using Propagation.Application.PropagationBatches.Queries.PropagationBatchList;
using SharedKernel.Application.Mediator;

namespace WebApplicationMvc.Controllers;

public class PropagationController(IMediator mediator) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> ListData(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PropagationBatchListQuery(), cancellationToken);
        return Json(result);
    }
}
