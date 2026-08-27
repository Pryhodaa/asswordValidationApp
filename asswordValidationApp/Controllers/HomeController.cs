using Microsoft.AspNetCore.Mvc;
using asswordValidationApp.Services;

namespace asswordValidationApp.Controllers;

public class HomeController : Controller
{
    private readonly IPasswordValidationService _validationService;

    public HomeController(IPasswordValidationService validationService)
    {
        _validationService = validationService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult CheckPassword([FromBody] string password)
    {
        var result = _validationService.ValidatePassword(password);
        return Json(result);
    }
}