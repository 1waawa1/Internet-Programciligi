using Microsoft.AspNetCore.Mvc;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;
using System.Diagnostics;

namespace AracKiralamaPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly CarRepository _carRepository;
        private readonly LocationRepository _locationRepository;
        private readonly SegmentRepository _segmentRepository;

        public HomeController(CarRepository carRepository, LocationRepository locationRepository, SegmentRepository segmentRepository)
        {
            _carRepository = carRepository;
            _locationRepository = locationRepository;
            _segmentRepository = segmentRepository;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeViewModel
            {
                Locations = await _locationRepository.GetActiveListAsync(),
                Segments = await _segmentRepository.GetActiveListAsync(),
                FeaturedCars = (await _carRepository.SearchAsync(null, null, null, null, null, null, null, "yeni", true)).Take(6).ToList()
            };
            return View(model);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult HttpError(int code)
        {
            ViewBag.Code = code;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
