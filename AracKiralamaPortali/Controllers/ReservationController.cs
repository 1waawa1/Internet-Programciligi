using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using AracKiralamaPortali.Helpers;
using AracKiralamaPortali.Hubs;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;
using AracKiralamaPortali.Mapping;

namespace AracKiralamaPortali.Controllers
{
    [Authorize]
    public class ReservationController : Controller
    {
        private readonly ReservationRepository _reservationRepository;
        private readonly CarRepository _carRepository;
        private readonly LocationRepository _locationRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IHubContext<BildirimHub> _hubContext;

        public ReservationController(ReservationRepository reservationRepository, CarRepository carRepository,
                                     LocationRepository locationRepository, UserManager<AppUser> userManager,
                                     IHubContext<BildirimHub> hubContext)
        {
            _reservationRepository = reservationRepository;
            _carRepository = carRepository;
            _locationRepository = locationRepository;
            _userManager = userManager;
            _hubContext = hubContext;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(Prefix = "Reservation")] ReservationModel model)
        {
            var car = await _carRepository.GetDetailAsync(model.CarId);
            if (car == null || !car.IsActive)
                return NotFound();

            if (ModelState.IsValid)
            {
                if (model.StartDate.Value.Date < DateTime.Today)
                    ModelState.AddModelError("", "Alış tarihi bugünden önce olamaz.");
                else if (model.EndDate.Value.Date <= model.StartDate.Value.Date)
                    ModelState.AddModelError("", "Dönüş tarihi alış tarihinden sonra olmalıdır.");
                else if ((model.EndDate.Value - model.StartDate.Value).TotalDays > 30)
                    ModelState.AddModelError("", "En fazla 30 günlük kiralama yapılabilir.");
                else if (!await _reservationRepository.IsCarAvailableAsync(car.Id, model.StartDate.Value, model.EndDate.Value))
                    ModelState.AddModelError("", "Araç seçtiğiniz tarihlerde dolu. Lütfen başka tarih seçin.");
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = ModelState.Values.SelectMany(x => x.Errors).First().ErrorMessage;
                return RedirectToAction("Detail", "Car", new { id = car.Id, start = model.StartDate?.ToString("yyyy-MM-dd"), end = model.EndDate?.ToString("yyyy-MM-dd") });
            }

            var user = await _userManager.GetUserAsync(User);
            var reservation = ReservationMapper.ToEntity(model, car, user);
            await _reservationRepository.AddAsync(reservation);

            await _hubContext.Clients.Group("Yoneticiler").SendAsync("YeniRezervasyon", new
            {
                id = reservation.Id,
                car = car.Brand.Name + " " + car.Model,
                user = user.FullName,
                dates = reservation.StartDate.ToString("dd.MM.yyyy") + " - " + reservation.EndDate.ToString("dd.MM.yyyy"),
                total = reservation.TotalPrice.Tl()
            });

            TempData["Message"] = "Rezervasyon talebiniz alındı. Onaylandığında bildirim alacaksınız.";
            return RedirectToAction("Detail", new { id = reservation.Id });
        }

        public async Task<IActionResult> Detail(int id)
        {
            var reservation = await _reservationRepository.GetDetailAsync(id);
            if (reservation == null || reservation.UserId != _userManager.GetUserId(User))
                return NotFound();
            return View(reservation);
        }

        public async Task<IActionResult> Index()
        {
            var list = await _reservationRepository.GetByUserAsync(_userManager.GetUserId(User));
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            if (reservation == null || reservation.UserId != _userManager.GetUserId(User))
                return Json(new ResultModel { Status = false, Message = "Rezervasyon bulunamadı." });

            if (reservation.Status != ReservationStatus.Beklemede && reservation.Status != ReservationStatus.Onaylandi)
                return Json(new ResultModel { Status = false, Message = "Bu rezervasyon artık iptal edilemez." });
            if (reservation.StartDate <= DateTime.Today)
                return Json(new ResultModel { Status = false, Message = "Alış günü gelmiş rezervasyon iptal edilemez." });

            reservation.Status = ReservationStatus.Iptal;
            await _reservationRepository.UpdateAsync(reservation);

            await _hubContext.Clients.Group("Yoneticiler").SendAsync("RezervasyonIptal", new { id = reservation.Id, user = User.Identity.Name });

            return Json(new ResultModel { Status = true, Message = "Rezervasyonunuz iptal edildi.", Data = CarOptions.StatusText(reservation.Status) });
        }
    }
}
