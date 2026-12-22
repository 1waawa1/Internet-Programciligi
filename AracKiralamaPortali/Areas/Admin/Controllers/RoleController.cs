using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.ViewModels;
using AracKiralamaPortali.Mapping;

namespace AracKiralamaPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;

        private static readonly string[] SystemRoles = { "Admin", "Musteri" };

        public RoleController(RoleManager<IdentityRole> roleManager, UserManager<AppUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.OrderBy(x => x.Name).ToListAsync();
            var model = new List<RoleModel>();
            foreach (var role in roles)
            {
                var users = await _userManager.GetUsersInRoleAsync(role.Name);
                model.Add(RoleMapper.ToViewModel(role, users.Count));
            }
            ViewBag.SystemRoles = SystemRoles;
            return View(model);
        }

        public IActionResult Add()
        {
            return View(new RoleModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(RoleModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _roleManager.CreateAsync(RoleMapper.ToEntity(model));
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }
            TempData["Message"] = "Rol eklendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
                return NotFound();
            return View(RoleMapper.ToViewModel(role));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(RoleModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id);
            if (role == null)
                return NotFound();

            if (SystemRoles.Contains(role.Name))
            {
                TempData["Error"] = $"'{role.Name}' sistem rolüdür, silinemez!";
                return RedirectToAction("Index");
            }

            await _roleManager.DeleteAsync(role);
            TempData["Message"] = "Rol silindi.";
            return RedirectToAction("Index");
        }
    }
}
