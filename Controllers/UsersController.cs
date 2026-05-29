using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MicroLearnEnglishLMS.Constants;
using MicroLearnEnglishLMS.Data;
using MicroLearnEnglishLMS.Filters;
using MicroLearnEnglishLMS.Models;
using MicroLearnEnglishLMS.Services;
using MicroLearnEnglishLMS.ViewModels;

namespace MicroLearnEnglishLMS.Controllers;

[AdminOnly]
public class UsersController : Controller
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Users.AsNoTracking().ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
            return NotFound();

        var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (user is null)
            return NotFound();

        return View(user);
    }

    public IActionResult Create()
    {
        PopulateRoles(Roles.Student);
        return View(new UserFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Password))
            ModelState.AddModelError(nameof(model.Password), "Password is required.");

        if (!ModelState.IsValid)
        {
            PopulateRoles(model.Role);
            return View(model);
        }

        if (await _context.Users.AnyAsync(u => u.Username == model.Username))
        {
            ModelState.AddModelError(nameof(model.Username), "Username is already taken.");
            PopulateRoles(model.Role);
            return View(model);
        }

        var user = new User
        {
            Username = model.Username,
            Password = PasswordHasher.Hash(model.Password!),
            Role = model.Role
        };

        _context.Add(user);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
            return NotFound();

        var user = await _context.Users.FindAsync(id);
        if (user is null)
            return NotFound();

        PopulateRoles(user.Role);
        return View(new UserFormViewModel
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UserFormViewModel model)
    {
        if (id != model.Id)
            return NotFound();

        if (!ModelState.IsValid)
        {
            PopulateRoles(model.Role);
            return View(model);
        }

        var user = await _context.Users.FindAsync(id);
        if (user is null)
            return NotFound();

        if (await _context.Users.AnyAsync(u => u.Username == model.Username && u.Id != id))
        {
            ModelState.AddModelError(nameof(model.Username), "Username is already taken.");
            PopulateRoles(model.Role);
            return View(model);
        }

        user.Username = model.Username;
        user.Role = model.Role;

        if (!string.IsNullOrWhiteSpace(model.Password))
            user.Password = PasswordHasher.Hash(model.Password);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
            return NotFound();

        var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (user is null)
            return NotFound();

        return View(user);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is not null)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private void PopulateRoles(string? selected = null)
    {
        ViewBag.Role = new SelectList(Roles.All, selected);
    }
}
