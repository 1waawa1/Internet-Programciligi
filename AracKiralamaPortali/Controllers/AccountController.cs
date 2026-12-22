using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;
using AracKiralamaPortali.Mapping;

namespace AracKiralamaPortali.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ReservationRepository _reservationRepository;

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
                                 ReservationRepository reservationRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _reservationRepository = reservationRepository;
        }

        public IActionResult Register()
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (model.LicenseDate.HasValue && model.LicenseDate.Value.Date > DateTime.Today)
                ModelState.AddModelError("LicenseDate", "Ehliyet tarihi ileri bir tarih olamaz!");

            if (!ModelState.IsValid)
                return View(model);

            var user = UserMapper.ToEntity(model);

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "Musteri");
            await _signInManager.SignInAsync(user, isPersistent: false);

            TempData["Message"] = $"Hoş geldin {user.FullName}! Kaydın tamamlandı.";
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Login(string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");
            return View(new LoginModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            AppUser user = model.UserName.Contains("@")
                ? await _userManager.FindByEmailAsync(model.UserName.Trim())
                : await _userManager.FindByNameAsync(model.UserName.Trim());

            if (user == null)
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı!");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    return Redirect(model.ReturnUrl);

                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    return RedirectToAction("Index", "Home", new { area = "Admin" });

                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                var lockoutEnd = await _userManager.GetLockoutEndDateAsync(user);
                if (lockoutEnd.HasValue && lockoutEnd.Value.Year > 9000)
                    ModelState.AddModelError("", "Hesabınız yönetici tarafından engellenmiştir.");
                else
                    ModelState.AddModelError("", "Çok fazla hatalı giriş yaptınız. Hesabınız 5 dakika kilitlendi.");
                return View(model);
            }

            ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı!");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            var model = new ProfileViewModel
            {
                User = user,
                Reservations = await _reservationRepository.GetByUserAsync(user.Id)
            };
            return View(model);
        }

        [Authorize]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            var model = UserMapper.ToProfileEditModel(user);
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(ProfileEditModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            UserMapper.MapToEntity(model, user);

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }

            TempData["Message"] = "Profiliniz güncellendi.";
            return RedirectToAction("Profile");
        }

        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }

            await _signInManager.RefreshSignInAsync(user);
            TempData["Message"] = "Şifreniz değiştirildi.";
            return RedirectToAction("Profile");
        }
    }
}
