using Microsoft.AspNetCore.Mvc;
using SkillSwap.Application.Interfaces;

namespace SkillSwap.API.Controllers;

[ApiController, Route("api/wallets")]
public sealed class WalletsController : ControllerBase
{
    private readonly IWalletService _walletService;

    public WalletsController(IWalletService walletService)
    {
        _walletService = walletService;
    }

    [HttpGet("{userId:int}")]
    public async Task<IActionResult> Get(int userId, CancellationToken ct)
    {
        var wallet = await _walletService.GetWalletAsync(userId, ct);
        return wallet is null ? NotFound() : Ok(wallet);
    }

    [HttpGet("{userId:int}/transactions")]
    public async Task<IActionResult> Transactions(int userId, CancellationToken ct)
    {
        return Ok(await _walletService.GetTransactionsAsync(userId, ct));
    }
}
