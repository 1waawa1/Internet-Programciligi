using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AracKiralamaPortali.Helpers;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;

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
        private readonly IWebHostEnvironment _env;   // wwwroot klasörünün yolunu bulmak için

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
        // Not: parametre adı "model" olamaz, çünkü Car/CarModel içinde "Model" adlı bir alan var (model binding karışır)
        public async Task<IActionResult> Add(CarModel vm)
        {
            await ValidateAsync(vm);
            if (!ModelState.IsValid)
            {
                await FillListsAsync(vm);
                return View(vm);
            }

            var car = new Car();
            Map(vm, car);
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

            // Entity -> ViewModel
            var model = new CarModel
            {
                Id = car.Id, BrandId = car.BrandId, Model = car.Model, Year = car.Year, Plate = car.Plate,
                FuelType = car.FuelType, Transmission = car.Transmission, SeatCount = car.SeatCount,
                DailyPrice = (int)car.DailyPrice, SegmentId = car.SegmentId, LocationId = car.LocationId,
                Description = car.Description, ImageUrl = car.ImageUrl, IsActive = car.IsActive
            };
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

            Map(vm, car);
            if (vm.Image != null)
            {
                // Yeni fotoğraf yüklendiyse eskisini sil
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
            // Rezervasyon geçmişi olan araç silinmez, pasif yapılır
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

        // AJAX: aracı kiralamaya aç / kapat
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

        // ---------- Yardımcı metotlar ----------
        private async Task ValidateAsync(CarModel model)
        {
            var imageError = FileHelper.Validate(model.Image);
            if (imageError != null)
                ModelState.AddModelError("Image", imageError);
            if (!string.IsNullOrWhiteSpace(model.Plate) && await _carRepository.PlateExistsAsync(NormalizePlate(model.Plate), model.Id))
                ModelState.AddModelError("Plate", "Bu plaka başka bir araçta kayıtlı!");
            if (model.FuelType != null && !CarOptions.FuelTypes.Contains(model.FuelType))
                ModelState.AddModelError("FuelType", "Geçersiz yakıt türü!");
            if (model.Transmission != null && !CarOptions.Transmissions.Contains(model.Transmission))
                ModelState.AddModelError("Transmission", "Geçersiz vites türü!");
        }

        // "34abc123" -> "34 ABC 123"
        private static string NormalizePlate(string plate)
        {
            var p = plate.Replace(" ", "").ToUpperInvariant();
            var city = p.Substring(0, 2);
            var letters = new string(p.Substring(2).TakeWhile(char.IsLetter).ToArray());
            var numbers = p.Substring(2 + letters.Length);
            return $"{city} {letters} {numbers}";
        }

        // ViewModel -> Entity
        private static void Map(CarModel model, Car car)
        {
            car.BrandId = model.BrandId.Value;
            car.Model = model.Model.Trim();
            car.Year = model.Year.Value;
            car.Plate = NormalizePlate(model.Plate);
            car.FuelType = model.FuelType;
            car.Transmission = model.Transmission;
            car.SeatCount = model.SeatCount.Value;
            car.DailyPrice = model.DailyPrice.Value;
            car.SegmentId = model.SegmentId.Value;
            car.LocationId = model.LocationId.Value;
            car.Description = model.Description;
            car.IsActive = model.IsActive;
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
