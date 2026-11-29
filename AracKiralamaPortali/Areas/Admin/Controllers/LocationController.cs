using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;

namespace AracKiralamaPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class LocationController : Controller
    {
        private readonly LocationRepository _locationRepository;

        public LocationController(LocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _locationRepository.GetListWithCarsAsync());
        }

        public IActionResult Add()
        {
            return View(new LocationModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(LocationModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _locationRepository.AddAsync(new Location
            {
                Name = model.Name.Trim(), City = model.City.Trim(), Address = model.Address, Phone = model.Phone, IsActive = model.IsActive
            });
            TempData["Message"] = "Şube eklendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var location = await _locationRepository.GetByIdAsync(id);
            if (location == null)
                return NotFound();
            return View(new LocationModel
            {
                Id = location.Id, Name = location.Name, City = location.City, Address = location.Address, Phone = location.Phone, IsActive = location.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(LocationModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var location = await _locationRepository.GetByIdAsync(model.Id);
            if (location == null)
                return NotFound();
            location.Name = model.Name.Trim();
            location.City = model.City.Trim();
            location.Address = model.Address;
            location.Phone = model.Phone;
            location.IsActive = model.IsActive;
            await _locationRepository.UpdateAsync(location);
            TempData["Message"] = "Şube güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var location = await _locationRepository.GetByIdAsync(id);
            if (location == null)
                return NotFound();
            return View(location);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Location model)
        {
            if (await _locationRepository.IsInUseAsync(model.Id))
            {
                TempData["Error"] = "Bu şubede araç veya rezervasyon kaydı olduğu için silinemez! Bunun yerine pasif yapabilirsiniz.";
                return RedirectToAction("Index");
            }
            await _locationRepository.DeleteAsync(model.Id);
            TempData["Message"] = "Şube silindi.";
            return RedirectToAction("Index");
        }
    }
}
