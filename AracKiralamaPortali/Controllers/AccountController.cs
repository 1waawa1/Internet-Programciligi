using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using AracKiralamaPortali.Helpers;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;
using System.Security.Claims;

namespace AracKiralamaPortali.Controllers
{
    // Cookie bazlı oturum açma / kapatma
    public class AccountController : Controller
    {
        private readonly UserRepository _userRepository;

        public AccountController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public IActionResult Login(string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
                return User.IsInRole("Admin") ? RedirectToAction("Index", "Home", new { area = "Admin" }) : RedirectToAction("Index", "Home");
            return View(new LoginModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // 1) Kullanıcıyı bul ve şifresini kontrol et
            var user = await _userRepository.GetByUserNameOrEmailAsync(model.UserName.Trim());
            if (user == null || !PasswordHelper.VerifyPassword(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı!");
                return View(model);
            }
            if (!user.IsActive)
            {
                ModelState.AddModelError("", "Hesabınız pasif durumdadır. Yönetici ile iletişime geçin.");
                return View(model);
            }

            // 2) Kullanıcı bilgilerini "claim" olarak hazırla (cookie'nin içine yazılacak bilgiler)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.GivenName, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)          // [Authorize(Roles = "Admin")] bunu kontrol eder
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            // 3) Oturumu aç: ASP.NET Core şifreli cookie'yi tarayıcıya yazar
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
                new AuthenticationProperties { IsPersistent = model.RememberMe });

            // Açık yönlendirme (open redirect) saldırısına karşı sadece site içi adreslere dön
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            if (user.Role == "Admin")
                return RedirectToAction("Index", "Home", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);   // cookie silinir
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
