using Microsoft.AspNetCore.Mvc;
using SkillSwap.Web.Services;

namespace SkillSwap.Web.Controllers;

public class DemoUserController : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Switch(int userId, string? returnUrl)
    {
        if (userId is >= 1 and <= 6)
            HttpContext.Session.SetInt32(DemoUser.SessionKey, userId);
        else
            HttpContext.Session.Remove(DemoUser.SessionKey);

        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToAction("Index", "Home");
    }
}