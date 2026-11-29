using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;

namespace AracKiralamaPortali.Areas.Admin.Controllers
{
    // [Area("Admin")]: /Admin/... adresi, Areas/Admin/Views altındaki view'lar
    // [Authorize(Roles = "Admin")]: sadece Admin rolü
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly CarRepository _carRepository;
        private readonly ReservationRepository _reservationRepository;
        private readonly UserRepository _userRepository;

        public HomeController(CarRepository carRepository, ReservationRepository reservationRepository, UserRepository userRepository)
        {
            _carRepository = carRepository;
            _reservationRepository = reservationRepository;
            _userRepository = userRepository;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var model = new DashboardViewModel
            {
                CarCount = await _carRepository.CountAsync(),
                ActiveCarCount = await _carRepository.Where(x => x.IsActive).CountAsync(),
                CustomerCount = await _userRepository.CustomerCountAsync(),
                PendingCount = await _reservationRepository.CountByStatusAsync(ReservationStatus.Beklemede),
                RentedCount = await _reservationRepository.CountByStatusAsync(ReservationStatus.Kirada),
                MonthlyRevenue = await _reservationRepository.MonthlyRevenueAsync(),
                LatestReservations = await _reservationRepository.GetLatestAsync(8),
                TodayPickups = (await _reservationRepository.SearchAsync(ReservationStatus.Onaylandi, null))
                               .Where(x => x.StartDate == today).ToList()
            };
            return View(model);
        }
    }
}
