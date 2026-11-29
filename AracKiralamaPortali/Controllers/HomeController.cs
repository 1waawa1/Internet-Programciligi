using Microsoft.AspNetCore.Mvc;
using AracKiralamaPortali.Models;
using System.Diagnostics;

namespace AracKiralamaPortali.Controllers
{
    public class HomeController : Controller
    {
        // Müşteri arayüzü (araç listesi, online rezervasyon) final aşamasında yapılacak; şimdilik karşılama sayfası.
        public IActionResult Index()
        {
            return View();
        }

        // 404 (bulunamadı) vb. durum kodları için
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
