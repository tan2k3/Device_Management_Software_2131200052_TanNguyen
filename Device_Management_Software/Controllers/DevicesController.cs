using Device_Management_Software.Models;
using Device_Management_Software.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Device_Management_Software.Controllers
{
    public class DevicesController : Controller
    {
        private readonly IDeviceRepository _repo;
        public DevicesController(IDeviceRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index(string searchString, DeviceStatus? statusFilter, int? categoryFilter)
        {
            var devices = _repo.GetDevices(searchString, statusFilter, categoryFilter);
            ViewData["CurrentFilter"] = searchString;
            ViewBag.StatusFilter = statusFilter;
            ViewBag.CategoryFilter = categoryFilter;
            ViewBag.Categories = new SelectList(_repo.GetCategories(), "Id", "Name", categoryFilter);

            return View(devices);
        }

        // GET: Create
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(_repo.GetCategories(), "Id", "Name");
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Device device)
        {
            if (ModelState.IsValid)
            {
                _repo.AddDevice(device);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(_repo.GetCategories(), "Id", "Name", device.CategoryId);
            return View(device);
        }

        // GET: Edit/5
        public IActionResult Edit(int id)
        {
            var device = _repo.GetDeviceById(id);
            if (device == null) return NotFound();
            ViewBag.CategoryId = new SelectList(_repo.GetCategories(), "Id", "Name", device.CategoryId);
            return View(device);
        }

        // POST: Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Device device)
        {
            if (id != device.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _repo.UpdateDevice(device);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(_repo.GetCategories(), "Id", "Name", device.CategoryId);
            return View(device);
        }

        // GET: Delete/5
        public IActionResult Delete(int id)
        {
            var device = _repo.GetDeviceById(id);
            if (device == null) return NotFound();
            return View(device);
        }

        // POST: Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _repo.DeleteDevice(id);
            return RedirectToAction(nameof(Index));
        }
    }
}