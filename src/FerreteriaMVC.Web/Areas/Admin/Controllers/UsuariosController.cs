using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FerreteriaMVC.Web.Models;

namespace FerreteriaMVC.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UsuariosController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsuariosController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Usuarios";
        var users = await _userManager.Users.ToListAsync();
        var model = new List<(ApplicationUser User, IList<string> Roles)>();
        foreach (var u in users)
            model.Add((u, await _userManager.GetRolesAsync(u)));
        ViewBag.UsersWithRoles = model;
        return View(users);
    }

    public async Task<IActionResult> Editar(string id)
    {
        ViewData["Title"] = "Editar Usuario";
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();
        ViewBag.UserRoles = await _userManager.GetRolesAsync(user);
        ViewBag.AllRoles = Roles.Todos;
        return View(user);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarRol(string userId, string rol)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();
        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        await _userManager.AddToRoleAsync(user, rol);
        TempData["Success"] = $"Rol de {user.NombreCompleto} cambiado a {rol}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(string userId, bool activo)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();
        user.Activo = activo;
        await _userManager.UpdateAsync(user);
        TempData["Success"] = activo ? "Usuario activado." : "Usuario desactivado.";
        return RedirectToAction(nameof(Index));
    }
}
