using HospitalManagement.Data;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers
{
    public class BillingController : Controller
    {
        private readonly AppDbContext _context;

        public BillingController(AppDbContext context)
        {
            _context = context;
        }

        // ---------------- INDEX ----------------
        public async Task<IActionResult> Index()
        {
            var data = await _context.Billings
                .Include(x => x.Patient)
                .ToListAsync();

            return View(data);
        }

        // ---------------- CREATE (GET) ----------------
        public IActionResult Create()
        {
            ViewBag.Patients = _context.Patients.ToList();
            return View();
        }

        // ---------------- CREATE (POST) ----------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Billing model)
        {
            ModelState.Remove("Patient");

            if (!ModelState.IsValid)
            {
                ViewBag.Patients = _context.Patients.ToList();

                return View(model);
            }                        
            model.TotalAmount =
                model.DoctorFee +
                model.BedCharges +
                model.MedicineCharges +
                model.TestCharges;
            
                _context.Billings.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            

        }

        // ---------------- EDIT (GET) ----------------
        public async Task<IActionResult> Edit(int id)
        {
            var billing = await _context.Billings.FindAsync(id);
            if (billing == null)
                return NotFound();

            ViewBag.Patients = new SelectList(
                _context.Patients,
                "Id",
                "Name",
                billing.PatientId
            );

            return View(billing);
        }

        // ---------------- EDIT (POST) ----------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Billing model)
        {
            // Server-side Total calculation
            model.TotalAmount =
                model.DoctorFee +
                model.BedCharges +
                model.MedicineCharges +
                model.TestCharges;

            if (ModelState.IsValid)
            {
                _context.Billings.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Reload dropdown if validation fails
            ViewBag.Patients = new SelectList(
                _context.Patients,
                "Id",
                "Name",
                model.PatientId
            );

            return View(model);
        }

        // ---------------- DETAILS ----------------
        public async Task<IActionResult> Details(int id)
        {
            var billing = await _context.Billings
                .Include(x => x.Patient)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (billing == null)
                return NotFound();

            return View(billing);
        }

        // ---------------- DELETE ----------------
        public async Task<IActionResult> Delete(int id)
        {
            var billing = await _context.Billings
                .Include(x => x.Patient)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (billing == null)
                return NotFound();

            return View(billing);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var billing = await _context.Billings.FindAsync(id);
            _context.Billings.Remove(billing);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}