using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MicroLearnEnglishLMS.Controllers;

public abstract class BaseController : Controller
{
    protected readonly ILogger Logger;

    protected BaseController(ILogger logger)
    {
        Logger = logger;
    }

    protected async Task<IActionResult> SafeExecuteAsync(
        Func<Task<IActionResult>> action,
        string fallbackAction = "Index")
    {
        try
        {
            return await action();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error in {Controller}/{Action}", RouteData.Values["controller"], RouteData.Values["action"]);
            TempData["Error"] = "A database error occurred. Please check your input and try again.";
            return RedirectToFallback(fallbackAction);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Unexpected error in {Controller}/{Action}", RouteData.Values["controller"], RouteData.Values["action"]);
            TempData["Error"] = "Something went wrong. Please try again later.";
            return RedirectToFallback(fallbackAction);
        }
    }

    protected IActionResult SafeExecute(Func<IActionResult> action, string fallbackAction = "Index")
    {
        try
        {
            return action();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Unexpected error in {Controller}/{Action}", RouteData.Values["controller"], RouteData.Values["action"]);
            TempData["Error"] = "Something went wrong. Please try again later.";
            return RedirectToFallback(fallbackAction);
        }
    }

    private IActionResult RedirectToFallback(string fallbackAction)
    {
        var controller = RouteData.Values["controller"]?.ToString() ?? "Home";
        return RedirectToAction(fallbackAction, controller);
    }
}
