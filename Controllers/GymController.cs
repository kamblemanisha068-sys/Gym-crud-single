using GYMCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace GYMCrud.Controllers
{
    public class GymController : Controller
    {
        private readonly GymDBContext db;

        public GymController(GymDBContext context)
        {
            this.db = context;
        }
        [HttpGet]
        public async Task< IActionResult> Index()
        {
            var gym = await db.Gyms.ToListAsync();
            return View(gym);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Gym obj)
        {
            if(ModelState.IsValid)
            {
                db.Gyms.Add(obj);
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Member Added SuccessFully";
                return RedirectToAction("Index");
            }
            return View(obj);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var gym = await db.Gyms.FindAsync(id);
            if ((gym == null))
            {
                return NotFound();
            }
            return View(gym);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Gym obj)
        {
            if(ModelState.IsValid)
            {
                db.Gyms.Update(obj);
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Member Updated Successfully";
                return RedirectToAction("Index");
            }
            return View(obj);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var gym = await db.Gyms.FindAsync(id);
            if(gym == null)
            {
                return NotFound();
            }
            return View(gym);
        }

        
        public async Task<IActionResult> Delete(int id)
        {
            var gym = await db.Gyms.FindAsync(id);
            if (gym != null)
            {
                db.Gyms.Remove(gym);
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Member Deleted Successfully";

            }
            else
            {
                TempData["ErrorMessage"] = "Member Not Found";
            }
            return RedirectToAction("Index");
        }
    }
}
