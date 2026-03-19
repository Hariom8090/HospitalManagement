using HospitalManagement.Data;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers
{
    public class WardController : Controller
    {
        private readonly AppDbContext _context;

        public WardController(AppDbContext context)
        {
            _context = context;
        }

        // ================== INDEX ==================
        public async Task<IActionResult> Index()
        {
            return View(await _context.Wards.ToListAsync());
        }

        // ================== DETAILS ==================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var ward = await _context.Wards.FirstOrDefaultAsync(w => w.Id == id);

            if (ward == null) return NotFound();

            return View(ward);
        }

        // ================== CREATE (GET) ==================
        public IActionResult Create()
        {
            return View();
        }

        // ================== CREATE (POST) ==================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ward ward)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ward);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(ward);
        }

        // ================== EDIT (GET) ==================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ward = await _context.Wards.FindAsync(id);
            if (ward == null) return NotFound();

            return View(ward);
        }

        // ================== EDIT (POST) ==================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ward ward)
        {
            if (id != ward.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(ward);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(ward);
        }

        // ================== DELETE (GET) ==================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ward = await _context.Wards.FirstOrDefaultAsync(w => w.Id == id);
            if (ward == null) return NotFound();

            return View(ward);
        }

        // ================== DELETE (POST) ==================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ward = await _context.Wards.FindAsync(id);
            _context.Wards.Remove(ward);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}