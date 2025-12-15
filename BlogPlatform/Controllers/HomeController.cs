using Microsoft.AspNetCore.Mvc;

namespace BlogPlatform.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}