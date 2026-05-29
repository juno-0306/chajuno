using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MicroLearnEnglishLMS.Constants;
using MicroLearnEnglishLMS.Data;
using MicroLearnEnglishLMS.Helpers;
using MicroLearnEnglishLMS.Models;
using MicroLearnEnglishLMS.Services;
using MicroLearnEnglishLMS.ViewModels;

namespace MicroLearnEnglishLMS.Controllers;

public class AccountController : BaseController
{
    private readonly AppDbContext _context;

    public AccountController(ILogger<AccountController> logger, AppDbContext context)
        : base(logger)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (HttpContext.Session.IsLoggedIn())
            return RedirectAfterLogin();

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Login(LoginViewModel model) =>
        SafeExecuteAsync(async () =>
        {
            if (string.IsNullOrWhiteSpace(model.Username))
                ModelState.AddModelError(nameof(model.Username), "Username is required.");
            if (string.IsNullOrWhiteSpace(model.Password))
                ModelState.AddModelError(nameof(model.Password), "Password is required.");

            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == model.Username);

            if (user is null || !PasswordHasher.Verify(model.Password, user.Password))
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View(model);
            }

            HttpContext.Session.SetUser(user.Id, user.Username, user.Role);

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            return RedirectAfterLogin(user.Role);
        }, "Login");

    [HttpGet]
    public IActionResult Register()
    {
        if (HttpContext.Session.IsLoggedIn())
            return RedirectAfterLogin();

        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Register(RegisterViewModel model) =>
        SafeExecuteAsync(async () =>
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _context.Users.AnyAsync(u => u.Username == model.Username))
            {
                ModelState.AddModelError(nameof(model.Username), "Username is already taken.");
                return View(model);
            }

            var user = new User
            {
                Username = model.Username.Trim(),
                Password = PasswordHasher.Hash(model.Password),
                Role = Roles.Student
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            HttpContext.Session.SetUser(user.Id, user.Username, user.Role);
            return RedirectAfterLogin(user.Role);
        }, "Register");

    public IActionResult Logout()
    {
        HttpContext.Session.ClearUser();
        return RedirectToAction("Login");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }

    private IActionResult RedirectAfterLogin(string? role = null)
    {
        role ??= HttpContext.Session.GetRole();
        if (role == Roles.Student)
            return RedirectToAction("Index", "Dashboard");

        return RedirectToAction("Index", "AdminDashboard");
    }
}
