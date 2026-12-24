using Antrakt.Services;
using Microsoft.AspNetCore.Mvc;

namespace Antrakt.Controllers;

[ApiController]
[Route("info")]
public sealed class InfoController : ControllerBase
{
    private readonly IAppInfoService _service;
    private readonly IWebHostEnvironment _environment;

    public InfoController(IAppInfoService service, IWebHostEnvironment environment)
    {
        _service = service;
        _environment = environment;
    }

    [HttpGet]
    public IActionResult Get() => Ok(_service.GetInfo(_environment.EnvironmentName));
}
