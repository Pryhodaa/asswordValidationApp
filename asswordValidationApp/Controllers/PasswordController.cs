using Microsoft.AspNetCore.Mvc;
using asswordValidationApp.Services;

namespace asswordValidationApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PasswordController : ControllerBase
{
    private readonly IPasswordValidationService _validationService;

    public PasswordController(IPasswordValidationService validationService)
    {
        _validationService = validationService;
    }

    [HttpGet("check")]
    public IActionResult Check([FromQuery] string password)
    {
        var result = _validationService.ValidatePassword(password);

        if (!result.IsValid)
        {
            return BadRequest(result);
        }

        return Ok(new { Status = "ОК", Message = "Пароль успішно пройшов усі шари перевірки!" });
    }

    [HttpPost("validate")]
    public IActionResult Validate([FromBody] string password)
    {
        var result = _validationService.ValidatePassword(password);

        if (!result.IsValid)
        {
            return BadRequest(result);
        }

        return Ok(new { Status = "ОК", Message = "Пароль успішно пройшов усі шари перевірки!" });
    }
}