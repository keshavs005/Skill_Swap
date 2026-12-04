using Microsoft.AspNetCore.Http;

namespace SkillSwap.Web.Services;

public static class DemoUser
{
    public const string SessionKey = "DemoUserId";

    public static int? GetDemoUserId(this ISession session) =>
        session.GetInt32(SessionKey);
}