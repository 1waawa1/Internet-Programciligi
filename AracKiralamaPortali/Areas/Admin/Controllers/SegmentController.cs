using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Repositories;
using AracKiralamaPortali.ViewModels;

namespace AracKiralamaPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SegmentController : Controller
    {
        private readonly SegmentRepository _segmentRepository;

        public SegmentController(SegmentRepository segmentRepository)
        {
            _segmentRepository = segmentRepository;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _segmentRepository.GetListWithCarsAsync());
        }

        public IActionResult Add()
        {
            return View(new SegmentModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(SegmentModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _segmentRepository.AddAsync(new Segment { Name = model.Name.Trim(), Description = model.Description, IsActive = model.IsActive });
            TempData["Message"] = "Sınıf eklendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var segment = await _segmentRepository.GetByIdAsync(id);
            if (segment == null)
                return NotFound();
            return View(new SegmentModel { Id = segment.Id, Name = segment.Name, Description = segment.Description, IsActive = segment.IsActive });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(SegmentModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var segment = await _segmentRepository.GetByIdAsync(model.Id);
            if (segment == null)
                return NotFound();
            segment.Name = model.Name.Trim();
            segment.Description = model.Description;
            segment.IsActive = model.IsActive;
            await _segmentRepository.UpdateAsync(segment);
            TempData["Message"] = "Sınıf güncellendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var segment = await _segmentRepository.GetByIdAsync(id);
            if (segment == null)
                return NotFound();
            return View(segment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Segment model)
        {
            if (await _segmentRepository.HasCarsAsync(model.Id))
            {
                TempData["Error"] = "Bu sınıfta araçlar olduğu için silinemez! Bunun yerine pasif yapabilirsiniz.";
                return RedirectToAction("Index");
            }
            await _segmentRepository.DeleteAsync(model.Id);
            TempData["Message"] = "Sınıf silindi.";
            return RedirectToAction("Index");
        }
    }
}
