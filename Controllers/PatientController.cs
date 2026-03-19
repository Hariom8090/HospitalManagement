using HospitalManagement.Data;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers
{
    public class PatientController : Controller
    {
        private readonly AppDbContext _context;

        public PatientController(AppDbContext context)
        {
            _context = context;
        }

        // ------------------- INDEX -----------------------
        public async Task<IActionResult> Index()
        {
            var data = await _context.Patients.Include(x => x.Ward).ToListAsync();
            return View(data);
        }

        // ------------------- CREATE (GET) -----------------------
        public IActionResult Create()
        {
            ViewBag.Wards = _context.Wards.ToList();
            return View();
        }

        // ------------------- CREATE (POST) -----------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Patient model)
        {
            if (!ModelState.IsValid)
            {
                foreach (var state in ModelState)
                {
                    foreach (var error in state.Value.Errors)
                    {
                        Console.WriteLine($"FIELD: {state.Key}  ERROR: {error.ErrorMessage}");
                    }
                }
            }
            if (ModelState.IsValid)
            {
                _context.Patients.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.Wards = _context.Wards.ToList();
            return View(model);
        }

        // ------------------- EDIT (GET) -----------------------
        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _context.Patients.FindAsync(id);

            if (patient == null)
                return NotFound();

            ViewBag.Wards = _context.Wards.ToList();
            return View(patient);
        }

        // ------------------- EDIT (POST) -----------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Patient model)
        {
            if (ModelState.IsValid)
            {
                _context.Patients.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.Wards = _context.Wards.ToList();
            return View(model);
        }

        // ------------------- DETAILS -----------------------
        public async Task<IActionResult> Details(int id)
        {
            var patient = await _context.Patients
                .Include(x => x.Ward)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (patient == null)
                return NotFound();

            return View(patient);
        }

        // ------------------- DELETE (GET) -----------------------
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _context.Patients
                .Include(x => x.Ward)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (patient == null)
                return NotFound();

            return View(patient);
        }

        // ------------------- DELETE (POST) -----------------------
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
