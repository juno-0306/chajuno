using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MicroLearnEnglishLMS.Helpers;

namespace MicroLearnEnglishLMS.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class LoginRequiredAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (!context.HttpContext.Session.IsLoggedIn())
        {
            context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl = context.HttpContext.Request.Path });
        }
    }
}
