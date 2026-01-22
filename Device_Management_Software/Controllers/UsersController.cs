using Device_Management_Software.Models;
using Device_Management_Software.Services;
using Microsoft.AspNetCore.Mvc;

namespace Device_Management_Software.Controllers
{
    public class UsersController : Controller
    {
        private readonly IDeviceRepository _repo;

        public UsersController(IDeviceRepository repo)
        {
            _repo = repo;
        }

        // GET: Users
        public IActionResult Index()
        {
            var users = _repo.GetUsers();
            return View(users);
        }

        // GET: Users/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {
                _repo.AddUser(user);
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: Users/Edit
        public IActionResult Edit(int id)
        {
            var user = _repo.GetUserById(id);
            if (user == null) return NotFound();
            return View(user);
        }

        // POST: Users/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, User user)
        {
            if (id != user.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _repo.UpdateUser(user);
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: Users/Delete
        public IActionResult Delete(int id)
        {
            var user = _repo.GetUserById(id);
            if (user == null) return NotFound();
            return View(user);
        }

        // POST: Users/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _repo.DeleteUser(id);
            return RedirectToAction(nameof(Index));
        }
    }
}