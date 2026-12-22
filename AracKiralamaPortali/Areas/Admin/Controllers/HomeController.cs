using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;

namespace AracKiralamaPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly CarRepository _carRepository;
        private readonly ReservationRepository _reservationRepository;
        private readonly UserManager<AppUser> _userManager;

        public HomeController(CarRepository carRepository, ReservationRepository reservationRepository, UserManager<AppUser> userManager)
        {
            _carRepository = carRepository;
            _reservationRepository = reservationRepository;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var model = new DashboardViewModel
            {
                CarCount = await _carRepository.CountAsync(),
                ActiveCarCount = await _carRepository.Where(x => x.IsActive).CountAsync(),
                CustomerCount = (await _userManager.GetUsersInRoleAsync("Musteri")).Count,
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
