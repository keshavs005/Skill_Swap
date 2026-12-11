using Microsoft.AspNetCore.Mvc;
using SkillSwap.Application.DTOs;
using SkillSwap.Application.Interfaces;

namespace SkillSwap.API.Controllers;

[ApiController, Route("api/skills")]
public sealed class SkillsController : ControllerBase
{
    private readonly ISkillService _skillService;

    public SkillsController(ISkillService skillService)
    {
        _skillService = skillService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SkillListItem>>> Get(string? search, int? categoryId, CancellationToken ct)
    {
        return Ok(await _skillService.SearchAsync(search, categoryId, ct));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SkillDetails>> Get(int id, CancellationToken ct)
    {
        var item = await _skillService.GetByIdAsync(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult> Post(CreateSkillRequest request, CancellationToken ct)
    {
        // Validation failures throw BusinessRuleException, which Program.cs turns into HTTP 400.
        var id = await _skillService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id }, id);
    }
}
