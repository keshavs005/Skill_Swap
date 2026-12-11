using Microsoft.AspNetCore.Mvc;
using SkillSwap.Application.Interfaces;

namespace SkillSwap.API.Controllers;

[ApiController, Route("api/profiles")]
public sealed class ProfilesController : ControllerBase
{
    private readonly IProfileService _profileService;

    public ProfilesController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken ct)
    {
        var profile = await _profileService.GetAsync(id, ct);
        return profile is null ? NotFound() : Ok(profile);
    }
}
