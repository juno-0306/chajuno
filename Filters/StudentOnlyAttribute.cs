using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MicroLearnEnglishLMS.Constants;
using MicroLearnEnglishLMS.Helpers;

namespace MicroLearnEnglishLMS.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class StudentOnlyAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var session = context.HttpContext.Session;

        if (!session.IsLoggedIn())
        {
            context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl = context.HttpContext.Request.Path });
            return;
        }

        if (session.GetRole() != Roles.Student)
        {
            context.Result = new RedirectToActionResult("Index", "Home", null);
        }
    }
}
