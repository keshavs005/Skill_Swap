using Microsoft.AspNetCore.Mvc;
using SkillSwap.Application.Interfaces;

namespace SkillSwap.API.Controllers;

[ApiController, Route("api/dashboard")]
public sealed class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("{userId:int}")]
    public async Task<IActionResult> Get(int userId, CancellationToken ct)
    {
        return Ok(await _dashboardService.GetAsync(userId, ct));
    }
}
