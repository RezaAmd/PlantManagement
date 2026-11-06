using Microsoft.AspNetCore.Mvc;

namespace WebApplicationMvc.Controllers;

public class PlantController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
