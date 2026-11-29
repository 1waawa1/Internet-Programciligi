using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;

namespace AracKiralamaPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BrandController : Controller
    {
        private readonly BrandRepository _brandRepository;

        public BrandController(BrandRepository brandRepository)
        {
            _brandRepository = brandRepository;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _brandRepository.GetListWithCarsAsync());
        }

        public IActionResult Add()
        {
            return View(new BrandModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(BrandModel model)
        {
            if (await _brandRepository.NameExistsAsync(model.Name))
                ModelState.AddModelError("Name", "Bu marka zaten kayıtlı!");
            if (!ModelState.IsValid)
                return View(model);

            await _brandRepository.AddAsync(new Brand { Name = model.Name.Trim(), IsActive = model.IsActive });
            TempData["Message"] = "Marka eklendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var brand = await _brandRepository.GetByIdAsync(id);
            if (brand == null)
                return NotFound();
            return View(new BrandModel { Id = brand.Id, Name = brand.Name, IsActive = brand.IsActive });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(BrandModel model)
        {
            if (await _brandRepository.NameExistsAsync(model.Name, model.Id))
                ModelState.AddModelError("Name", "Bu marka zaten kayıtlı!");
            if (!ModelState.IsValid)
                return View(model);

            var brand = await _brandRepository.GetByIdAsync(model.Id);
            if (brand == null)
                return NotFound();
            brand.Name = model.Name.Trim();
            brand.IsActive = model.IsActive;
            await _brandRepository.UpdateAsync(brand);
            TempData["Message"] = "Marka güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var brand = await _brandRepository.GetByIdAsync(id);
            if (brand == null)
                return NotFound();
            return View(brand);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Brand model)
        {
            if (await _brandRepository.HasCarsAsync(model.Id))
            {
                TempData["Error"] = "Bu markaya ait araçlar olduğu için silinemez! Bunun yerine pasif yapabilirsiniz.";
                return RedirectToAction("Index");
            }
            await _brandRepository.DeleteAsync(model.Id);
            TempData["Message"] = "Marka silindi.";
            return RedirectToAction("Index");
        }
    }
}
