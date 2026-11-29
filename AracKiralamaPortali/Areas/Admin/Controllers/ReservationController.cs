using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AracKiralamaPortali.Helpers;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;

namespace AracKiralamaPortali.Areas.Admin.Controllers
{
    // Rezervasyon yönetimi: listeleme, yeni rezervasyon (telefonla / şubeden gelen müşteri için), durum değiştirme
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReservationController : Controller
    {
        private readonly ReservationRepository _reservationRepository;
        private readonly CarRepository _carRepository;
        private readonly UserRepository _userRepository;
        private readonly LocationRepository _locationRepository;

        public ReservationController(ReservationRepository reservationRepository, CarRepository carRepository,
                                     UserRepository userRepository, LocationRepository locationRepository)
        {
            _reservationRepository = reservationRepository;
            _carRepository = carRepository;
            _userRepository = userRepository;
            _locationRepository = locationRepository;
        }

        public async Task<IActionResult> Index(ReservationStatus? status, string q)
        {
            ViewBag.Status = status;
            ViewBag.Q = q;
            return View(await _reservationRepository.SearchAsync(status, q));
        }

        public async Task<IActionResult> Detail(int id)
        {
            var reservation = await _reservationRepository.GetDetailAsync(id);
            if (reservation == null)
                return NotFound();
            return View(reservation);
        }

        public async Task<IActionResult> Add()
        {
            var model = new ReservationModel
            {
                StartDate = DateTime.Today.AddDays(1),
                EndDate = DateTime.Today.AddDays(4)
            };
            await FillListsAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ReservationModel model)
        {
            Car car = model.CarId.HasValue ? await _carRepository.GetByIdAsync(model.CarId.Value) : null;

            // ---- İş kuralları ----
            if (ModelState.IsValid)
            {
                if (car == null || !car.IsActive)
                    ModelState.AddModelError("CarId", "Araç bulunamadı veya kiralamaya kapalı!");
                else if (model.StartDate.Value.Date < DateTime.Today)
                    ModelState.AddModelError("StartDate", "Alış tarihi bugünden önce olamaz!");
                else if (model.EndDate.Value.Date <= model.StartDate.Value.Date)
                    ModelState.AddModelError("EndDate", "Dönüş tarihi alış tarihinden sonra olmalıdır!");
                else if ((model.EndDate.Value - model.StartDate.Value).TotalDays > 30)
                    ModelState.AddModelError("EndDate", "En fazla 30 günlük kiralama yapılabilir!");
                else if (!await _reservationRepository.IsCarAvailableAsync(car.Id, model.StartDate.Value, model.EndDate.Value))
                    ModelState.AddModelError("", "Araç seçilen tarihlerde dolu! Başka tarih veya araç seçin.");
            }

            if (!ModelState.IsValid)
            {
                await FillListsAsync(model);
                return View(model);
            }

            // ViewModel -> Entity. Fiyat rezervasyon anında hesaplanıp kaydedilir.
            var reservation = new Reservation
            {
                UserId = model.UserId.Value,
                CarId = car.Id,
                PickupLocationId = model.PickupLocationId.Value,
                ReturnLocationId = model.ReturnLocationId.Value,
                StartDate = model.StartDate.Value.Date,
                EndDate = model.EndDate.Value.Date,
                DayCount = PriceHelper.DayCount(model.StartDate.Value, model.EndDate.Value),
                DailyPrice = car.DailyPrice,
                TotalPrice = PriceHelper.Total(car.DailyPrice, model.StartDate.Value, model.EndDate.Value),
                Note = model.Note,
                Status = ReservationStatus.Onaylandi
            };
            await _reservationRepository.AddAsync(reservation);
            TempData["Message"] = $"#{reservation.Id} numaralı rezervasyon oluşturuldu. Tutar: {reservation.TotalPrice.Tl()}";
            return RedirectToAction("Index");
        }

        // AJAX: formda tarih/araç değiştikçe müsaitlik ve ücreti hesaplar (sayfa yenilenmez)
        [HttpGet]
        public async Task<IActionResult> CalculatePrice(int? carId, DateTime? start, DateTime? end)
        {
            if (!carId.HasValue)
                return Json(new PriceResultModel { Message = "Araç seçiniz." });
            var car = await _carRepository.GetByIdAsync(carId.Value);
            if (car == null)
                return Json(new PriceResultModel { Message = "Araç bulunamadı." });
            if (!start.HasValue || !end.HasValue)
                return Json(new PriceResultModel { Message = "Alış ve dönüş tarihini seçiniz." });
            if (start.Value.Date < DateTime.Today)
                return Json(new PriceResultModel { Message = "Alış tarihi bugünden önce olamaz." });
            if (end.Value.Date <= start.Value.Date)
                return Json(new PriceResultModel { Message = "Dönüş tarihi alış tarihinden sonra olmalıdır." });
            if ((end.Value - start.Value).TotalDays > 30)
                return Json(new PriceResultModel { Message = "En fazla 30 günlük kiralama yapılabilir." });

            bool available = await _reservationRepository.IsCarAvailableAsync(car.Id, start.Value, end.Value);
            int days = PriceHelper.DayCount(start.Value, end.Value);
            return Json(new PriceResultModel
            {
                Available = available,
                DayCount = days,
                DailyPrice = car.DailyPrice.Tl(),
                TotalPrice = PriceHelper.Total(car.DailyPrice, start.Value, end.Value).Tl(),
                Discount = days >= PriceHelper.DiscountDays,
                Message = available ? "Araç bu tarihlerde müsait." : "Araç bu tarihlerde dolu!"
            });
        }

        // AJAX: rezervasyon durumunu değiştir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, ReservationStatus status)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            if (reservation == null)
                return Json(new ResultModel { Status = false, Message = "Rezervasyon bulunamadı." });

            if (reservation.Status == ReservationStatus.Iptal && status != ReservationStatus.Iptal
                && !await _reservationRepository.IsCarAvailableAsync(reservation.CarId, reservation.StartDate, reservation.EndDate, reservation.Id))
                return Json(new ResultModel { Status = false, Message = "Araç bu tarihlerde başka bir rezervasyonda, tekrar açılamaz." });

            reservation.Status = status;
            await _reservationRepository.UpdateAsync(reservation);
            return Json(new ResultModel
            {
                Status = true,
                Message = "#" + reservation.Id + " durumu: " + CarOptions.StatusText(status),
                Data = new { text = CarOptions.StatusText(status), color = CarOptions.StatusColor(status) }
            });
        }

        private async Task FillListsAsync(ReservationModel model)
        {
            model.Users = (await _userRepository.GetActiveCustomersAsync())
                .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.FullName + " (" + x.UserName + ")" }).ToList();
            model.Cars = (await _carRepository.SearchAsync(null, null, null, null, null, null, null, "fiyat-artan", true))
                .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = $"{x.Brand.Name} {x.Model} · {x.Plate} · {x.DailyPrice.Tl()}/gün" }).ToList();
            model.Locations = (await _locationRepository.GetActiveListAsync())
                .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.City + " - " + x.Name }).ToList();
        }
    }
}
