using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AracKiralamaPortali.Helpers;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;
using System.Security.Claims;

namespace AracKiralamaPortali.Areas.Admin.Controllers
{
    // Kullanıcı (yönetici ve müşteri) yönetimi
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserRepository _userRepository;

        public UserController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // Giriş yapmış kullanıcının Id'si (cookie'deki NameIdentifier claim'i)
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        public async Task<IActionResult> Index()
        {
            return View(await _userRepository.GetListWithReservationsAsync());
        }

        public IActionResult Add()
        {
            return View(new UserModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(UserModel model)
        {
            if (string.IsNullOrEmpty(model.Password))
                ModelState.AddModelError("Password", "Şifre giriniz!");
            await CheckUniqueAsync(model);
            if (!ModelState.IsValid)
                return View(model);

            var user = new User { PasswordHash = PasswordHelper.HashPassword(model.Password) };
            Map(model, user);
            await _userRepository.AddAsync(user);
            TempData["Message"] = "Kullanıcı eklendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return NotFound();
            return View(new UserModel
            {
                Id = user.Id, UserName = user.UserName, FullName = user.FullName, Email = user.Email, Phone = user.Phone,
                DriverLicenseNumber = user.DriverLicenseNumber, Role = user.Role, IsActive = user.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UserModel model)
        {
            await CheckUniqueAsync(model);
            if (model.Id == CurrentUserId && (model.Role != "Admin" || !model.IsActive))
                ModelState.AddModelError("", "Kendi yetkinizi düşüremez veya kendinizi pasif yapamazsınız!");
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userRepository.GetByIdAsync(model.Id);
            if (user == null)
                return NotFound();
            Map(model, user);
            if (!string.IsNullOrEmpty(model.Password))
                user.PasswordHash = PasswordHelper.HashPassword(model.Password);   // şifre sadece yazıldıysa değişir
            await _userRepository.UpdateAsync(user);
            TempData["Message"] = "Kullanıcı güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return NotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(User item)
        {
            if (item.Id == CurrentUserId)
            {
                TempData["Error"] = "Kendi hesabınızı silemezsiniz!";
                return RedirectToAction("Index");
            }
            await _userRepository.DeleteWithReservationsAsync(item.Id);
            TempData["Message"] = "Kullanıcı ve rezervasyonları silindi.";
            return RedirectToAction("Index");
        }

        // AJAX: kullanıcıyı aktif / pasif yap (pasif kullanıcı giriş yapamaz)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            if (id == CurrentUserId)
                return Json(new ResultModel { Status = false, Message = "Kendinizi pasif yapamazsınız!" });

            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return Json(new ResultModel { Status = false, Message = "Kullanıcı bulunamadı." });

            user.IsActive = !user.IsActive;
            await _userRepository.UpdateAsync(user);
            return Json(new ResultModel { Status = true, Message = user.IsActive ? "Kullanıcı aktif edildi." : "Kullanıcı pasif yapıldı.", Data = user.IsActive });
        }

        private async Task CheckUniqueAsync(UserModel model)
        {
            if (await _userRepository.UserNameExistsAsync(model.UserName, model.Id))
                ModelState.AddModelError("UserName", "Bu kullanıcı adı zaten kullanılıyor!");
            if (await _userRepository.EmailExistsAsync(model.Email, model.Id))
                ModelState.AddModelError("Email", "Bu e-posta zaten kayıtlı!");
            if (model.Role != "Admin" && model.Role != "Musteri")
                ModelState.AddModelError("Role", "Geçersiz yetki!");
        }

        // ViewModel -> Entity
        private static void Map(UserModel model, User user)
        {
            user.UserName = model.UserName.Trim();
            user.FullName = model.FullName.Trim();
            user.Email = model.Email.Trim();
            user.Phone = model.Phone;
            user.DriverLicenseNumber = model.DriverLicenseNumber;
            user.Role = model.Role;
            user.IsActive = model.IsActive;
        }
    }
}
