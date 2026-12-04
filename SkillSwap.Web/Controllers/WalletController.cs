using Microsoft.AspNetCore.Mvc;
using SkillSwap.Web.Models;
using SkillSwap.Web.Services;

namespace SkillSwap.Web.Controllers;

public class WalletController(SkillSwapApiClient api) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var userId = HttpContext.Session.GetDemoUserId();
        if (userId is null)
            return View("ChooseUser");

        var wallet = await api.GetWalletAsync(userId.Value, ct);
        if (wallet is null)
            return NotFound();

        var transactions = await api.GetTransactionsAsync(userId.Value, ct);
        return View(new WalletViewModel { Wallet = wallet, Transactions = transactions });
    }
}