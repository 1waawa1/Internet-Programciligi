using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using AracKiralamaPortali.Helpers;
using AracKiralamaPortali.Hubs;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;

namespace AracKiralamaPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReservationController : Controller
    {
        private readonly ReservationRepository _reservationRepository;
        private readonly IHubContext<BildirimHub> _hubContext;

        public ReservationController(ReservationRepository reservationRepository, IHubContext<BildirimHub> hubContext)
        {
            _reservationRepository = reservationRepository;
            _hubContext = hubContext;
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

            await _hubContext.Clients.User(reservation.UserId).SendAsync("RezervasyonDurumu", new
            {
                id = reservation.Id,
                status = CarOptions.StatusText(status),
                color = CarOptions.StatusColor(status)
            });

            return Json(new ResultModel
            {
                Status = true,
                Message = "#" + reservation.Id + " durumu: " + CarOptions.StatusText(status),
                Data = new { text = CarOptions.StatusText(status), color = CarOptions.StatusColor(status) }
            });
        }
    }
}
