using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MicroLearnEnglishLMS.Constants;
using MicroLearnEnglishLMS.Helpers;
using MicroLearnEnglishLMS.Models;

namespace MicroLearnEnglishLMS.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (HttpContext.Session.IsLoggedIn())
        {
            if (HttpContext.Session.GetRole() == Roles.Student)
                return RedirectToAction("Index", "Dashboard");
            if (HttpContext.Session.IsAdmin())
                return RedirectToAction("Index", "AdminDashboard");
        }

        return View();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
