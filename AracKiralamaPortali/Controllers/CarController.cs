using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AracKiralamaPortali.Helpers;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;
using AracKiralamaPortali.Mapping;

namespace AracKiralamaPortali.Controllers
{
    public class CarController : Controller
    {
        private readonly CarRepository _carRepository;
        private readonly LocationRepository _locationRepository;
        private readonly SegmentRepository _segmentRepository;
        private readonly BrandRepository _brandRepository;
        private readonly ReservationRepository _reservationRepository;

        public CarController(CarRepository carRepository, LocationRepository locationRepository, SegmentRepository segmentRepository,
                             BrandRepository brandRepository, ReservationRepository reservationRepository)
        {
            _carRepository = carRepository;
            _locationRepository = locationRepository;
            _segmentRepository = segmentRepository;
            _brandRepository = brandRepository;
            _reservationRepository = reservationRepository;
        }

        public async Task<IActionResult> Index(int? locationId, int? segmentId, int? brandId, string fuel, string transmission,
                                               DateTime? start, DateTime? end, string sort)
        {
            if (start.HasValue && start.Value.Date < DateTime.Today) start = DateTime.Today;
            if (start.HasValue && end.HasValue && end <= start) end = null;

            var model = new CarListViewModel
            {
                LocationId = locationId, SegmentId = segmentId, BrandId = brandId,
                Fuel = fuel, Transmission = transmission, Start = start, End = end, Sort = sort,
                Cars = await _carRepository.SearchAsync(locationId, segmentId, brandId, fuel, transmission, start, end, sort, true),
                Locations = await _locationRepository.GetActiveListAsync(),
                Segments = await _segmentRepository.GetActiveListAsync(),
                Brands = await _brandRepository.GetActiveListAsync()
            };
            return View(model);
        }

        public async Task<IActionResult> Detail(int id, DateTime? start, DateTime? end)
        {
            var car = await _carRepository.GetDetailAsync(id);
            if (car == null || !car.IsActive)
                return NotFound();

            var locations = await _locationRepository.GetActiveListAsync();
            var model = new CarDetailViewModel
            {
                Car = car,
                Locations = locations.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.City + " - " + x.Name }).ToList(),
                Reservation = ReservationMapper.ToViewModel(car, start, end)
            };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> CalculatePrice(int carId, DateTime? start, DateTime? end)
        {
            var car = await _carRepository.GetByIdAsync(carId);
            if (car == null)
                return Json(new PriceResultModel { Available = false, Message = "Araç bulunamadı." });

            if (!start.HasValue || !end.HasValue)
                return Json(new PriceResultModel { Available = false, Message = "Lütfen alış ve dönüş tarihini seçin." });
            if (start.Value.Date < DateTime.Today)
                return Json(new PriceResultModel { Available = false, Message = "Alış tarihi bugünden önce olamaz." });
            if (end.Value.Date <= start.Value.Date)
                return Json(new PriceResultModel { Available = false, Message = "Dönüş tarihi alış tarihinden sonra olmalıdır." });
            if ((end.Value - start.Value).TotalDays > 30)
                return Json(new PriceResultModel { Available = false, Message = "En fazla 30 günlük kiralama yapılabilir." });

            bool available = await _reservationRepository.IsCarAvailableAsync(carId, start.Value, end.Value);
            int days = PriceHelper.DayCount(start.Value, end.Value);
            return Json(new PriceResultModel
            {
                Available = available,
                DayCount = days,
                DailyPrice = car.DailyPrice.Tl(),
                TotalPrice = PriceHelper.Total(car.DailyPrice, start.Value, end.Value).Tl(),
                Discount = days >= PriceHelper.DiscountDays,
                Message = available ? "Araç bu tarihlerde müsait." : "Araç bu tarihlerde dolu. Lütfen başka tarih seçin."
            });
        }
    }
}
