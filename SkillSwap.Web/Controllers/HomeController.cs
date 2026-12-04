using Microsoft.AspNetCore.Mvc;
using SkillSwap.Web.Models;
using SkillSwap.Web.Services;
using System.Diagnostics;

namespace SkillSwap.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SkillSwapApiClient _apiClient;

        public HomeController(ILogger<HomeController> logger, SkillSwapApiClient apiClient)
        {
            _logger = logger;
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var userId = HttpContext.Session.GetDemoUserId();
            if (userId is not null)
            {
                var wallet = await _apiClient.GetWalletAsync(userId.Value, ct);
                if (wallet is not null)
                    ViewData["Balance"] = wallet.AvailableCredits;
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
