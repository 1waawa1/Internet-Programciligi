using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AracKiralamaPortali.Helpers;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;
using AracKiralamaPortali.Mapping;

namespace AracKiralamaPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CarController : Controller
    {
        private readonly CarRepository _carRepository;
        private readonly BrandRepository _brandRepository;
        private readonly SegmentRepository _segmentRepository;
        private readonly LocationRepository _locationRepository;
        private readonly IWebHostEnvironment _env;

        public CarController(CarRepository carRepository, BrandRepository brandRepository, SegmentRepository segmentRepository,
                             LocationRepository locationRepository, IWebHostEnvironment env)
        {
            _carRepository = carRepository;
            _brandRepository = brandRepository;
            _segmentRepository = segmentRepository;
            _locationRepository = locationRepository;
            _env = env;
        }

        public async Task<IActionResult> Index(int? locationId, int? segmentId, int? brandId)
        {
            ViewBag.Locations = await _locationRepository.GetAllAsync();
            ViewBag.Segments = await _segmentRepository.GetAllAsync();
            ViewBag.Brands = await _brandRepository.GetAllAsync();
            ViewBag.LocationId = locationId;
            ViewBag.SegmentId = segmentId;
            ViewBag.BrandId = brandId;

            var cars = await _carRepository.SearchAsync(locationId, segmentId, brandId, null, null, null, null, "fiyat-artan", false);
            return View(cars);
        }

        public async Task<IActionResult> Add()
        {
            var model = new CarModel();
            await FillListsAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CarModel vm)
        {
            await ValidateAsync(vm);
            if (!ModelState.IsValid)
            {
                await FillListsAsync(vm);
                return View(vm);
            }

            var car = new Car();
            CarMapper.MapToEntity(vm, car);
            if (vm.Image != null)
                car.ImageUrl = await FileHelper.SaveCarImageAsync(vm.Image, _env.WebRootPath);

            await _carRepository.AddAsync(car);
            TempData["Message"] = "Araç eklendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var car = await _carRepository.GetByIdAsync(id);
            if (car == null)
                return NotFound();

            var model = CarMapper.ToViewModel(car);
            await FillListsAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(CarModel vm)
        {
            var car = await _carRepository.GetByIdAsync(vm.Id);
            if (car == null)
                return NotFound();

            await ValidateAsync(vm);
            if (!ModelState.IsValid)
            {
                vm.ImageUrl = car.ImageUrl;
                await FillListsAsync(vm);
                return View(vm);
            }

            CarMapper.MapToEntity(vm, car);
            if (vm.Image != null)
            {
                FileHelper.DeleteCarImage(car.ImageUrl, _env.WebRootPath);
                car.ImageUrl = await FileHelper.SaveCarImageAsync(vm.Image, _env.WebRootPath);
            }
            await _carRepository.UpdateAsync(car);
            TempData["Message"] = "Araç güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var car = await _carRepository.GetDetailAsync(id);
            if (car == null)
                return NotFound();
            return View(car);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Car item)
        {
            if (await _carRepository.HasReservationsAsync(item.Id))
            {
                TempData["Error"] = "Bu aracın rezervasyon geçmişi olduğu için silinemez! Bunun yerine pasif yapabilirsiniz.";
                return RedirectToAction("Index");
            }
            var car = await _carRepository.GetByIdAsync(item.Id);
            if (car != null)
            {
                FileHelper.DeleteCarImage(car.ImageUrl, _env.WebRootPath);
                await _carRepository.DeleteAsync(car.Id);
            }
            TempData["Message"] = "Araç silindi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var car = await _carRepository.GetByIdAsync(id);
            if (car == null)
                return Json(new ResultModel { Status = false, Message = "Araç bulunamadı." });

            car.IsActive = !car.IsActive;
            await _carRepository.UpdateAsync(car);
            return Json(new ResultModel { Status = true, Message = car.IsActive ? "Araç kiralamaya açıldı." : "Araç kiralamaya kapatıldı.", Data = car.IsActive });
        }

        private async Task ValidateAsync(CarModel model)
        {
            var imageError = FileHelper.Validate(model.Image);
            if (imageError != null)
                ModelState.AddModelError("Image", imageError);
            if (!string.IsNullOrWhiteSpace(model.Plate) && await _carRepository.PlateExistsAsync(CarMapper.NormalizePlate(model.Plate), model.Id))
                ModelState.AddModelError("Plate", "Bu plaka başka bir araçta kayıtlı!");
            if (model.FuelType != null && !CarOptions.FuelTypes.Contains(model.FuelType))
                ModelState.AddModelError("FuelType", "Geçersiz yakıt türü!");
            if (model.Transmission != null && !CarOptions.Transmissions.Contains(model.Transmission))
                ModelState.AddModelError("Transmission", "Geçersiz vites türü!");
        }

        private async Task FillListsAsync(CarModel model)
        {
            model.Brands = (await _brandRepository.GetAllAsync()).OrderBy(x => x.Name)
                .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList();
            model.Segments = (await _segmentRepository.GetAllAsync()).OrderBy(x => x.Name)
                .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList();
            model.Locations = (await _locationRepository.GetAllAsync()).OrderBy(x => x.City)
                .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.City + " - " + x.Name }).ToList();
        }
    }
}
