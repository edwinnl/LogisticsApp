using Microsoft.AspNetCore.Mvc;
using Logistics.Application.Interfaces;
using Logistics.Application.DTOs;

namespace Logistics.Web.Controllers
{
    public class TransporterController : Controller
    {
        private readonly ITransporterService _service;

        public TransporterController(ITransporterService service)
        {
            _service = service;
        }

        // GET: Transporter
        public async Task<IActionResult> Index()
        {
            var transporters = await _service.GetAllAsync();
            return View(transporters);
        }

        // GET: Transporter/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Transporter/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TransporterDto dto)
        {
            if (ModelState.IsValid)
            {
                await _service.CreateAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            return View(dto);
        }

        // GET: Transporter/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            var transporter = await _service.GetByIdAsync(id);
            if (transporter == null)
            {
                return NotFound();
            }
            return View(transporter);
        }

        // POST: Transporter/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, TransporterDto dto)
        {
            if (id != dto.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _service.UpdateAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            return View(dto);
        }

        // GET: Transporter/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            var transporter = await _service.GetByIdAsync(id);
            if (transporter == null)
            {
                return NotFound();
            }
            return View(transporter);
        }

        // POST: Transporter/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
