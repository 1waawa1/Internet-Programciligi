using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;
using AracKiralamaPortali.Mapping;

namespace AracKiralamaPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ReservationRepository _reservationRepository;

        public UserController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager,
                              ReservationRepository reservationRepository)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _reservationRepository = reservationRepository;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.OrderByDescending(x => x.Created).ToListAsync();
            var model = new List<UserModel>();
            foreach (var user in users)
            {
                var reservationCount = await _reservationRepository.CountByUserAsync(user.Id);
                var isLocked = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.Now;
                var roles = (await _userManager.GetRolesAsync(user)).ToList();
                model.Add(UserMapper.ToViewModel(user, reservationCount, isLocked, roles));
            }
            return View(model);
        }

        public async Task<IActionResult> Roles(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var model = UserMapper.ToUserRoleModel(user);
            var roles = await _roleManager.Roles.OrderBy(x => x.Name).ToListAsync();
            foreach (var role in roles)
            {
                model.Roles.Add(RoleMapper.ToRoleCheckModel(role, await _userManager.IsInRoleAsync(user, role.Name)));
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Roles(UserRoleModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
                return NotFound();

            if (user.Id == _userManager.GetUserId(User) &&
                !model.Roles.Any(x => x.RoleName == "Admin" && x.IsSelected))
            {
                TempData["Error"] = "Kendi Admin yetkinizi kaldıramazsınız!";
                return RedirectToAction("Roles", new { id = user.Id });
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            var selectedRoles = model.Roles.Where(x => x.IsSelected).Select(x => x.RoleName).ToList();

            await _userManager.AddToRolesAsync(user, selectedRoles.Except(currentRoles));
            await _userManager.RemoveFromRolesAsync(user, currentRoles.Except(selectedRoles));

            await _userManager.UpdateSecurityStampAsync(user);

            TempData["Message"] = $"{user.UserName} kullanıcısının rolleri güncellendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return Json(new ResultModel { Status = false, Message = "Kullanıcı bulunamadı." });

            if (user.Id == _userManager.GetUserId(User))
                return Json(new ResultModel { Status = false, Message = "Kendinizi engelleyemezsiniz!" });

            bool isLocked = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.Now;
            if (isLocked)
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
            }
            else
            {
                await _userManager.SetLockoutEnabledAsync(user, true);
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            }
            await _userManager.UpdateSecurityStampAsync(user);

            return Json(new ResultModel
            {
                Status = true,
                Message = isLocked ? "Kullanıcının engeli kaldırıldı." : "Kullanıcı engellendi.",
                Data = !isLocked
            });
        }

        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(AppUser model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
                return NotFound();

            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["Error"] = "Kendi hesabınızı silemezsiniz!";
                return RedirectToAction("Index");
            }

            await _reservationRepository.DeleteByUserAsync(user.Id);
            await _userManager.DeleteAsync(user);
            TempData["Message"] = "Kullanıcı ve rezervasyonları silindi.";
            return RedirectToAction("Index");
        }
    }
}
