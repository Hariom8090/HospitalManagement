using HospitalManagement.Data;
using HospitalManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class DashboardController : Controller
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var model = new DashboardVM
        {
            PatientCount = _context.Patients.Count(),
            DoctorCount = _context.Doctors.Count(),
            WardCount = _context.Wards.Count(),
            AppointmentCount = _context.Appointments.Count(),
            BillingCount = _context.Billings.Count(),

            RecentAppointments = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.Date)
                .Take(5)
                .ToList()
        };

        return View(model);
    }
}