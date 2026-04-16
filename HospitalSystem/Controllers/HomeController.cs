using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HospitalSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly HospitalContext _context;

        public HomeController(HospitalContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.PatientsCount = await _context.Patients.CountAsync();
            ViewBag.DoctorsCount = await _context.Doctors.CountAsync();
            ViewBag.AppointmentsCount = await _context.Appointments.CountAsync();
            ViewBag.PrescriptionsCount = await _context.Prescriptions.CountAsync();
            ViewBag.ScheduledCount = await _context.Appointments.CountAsync(a => a.Status == "مجدول");
            ViewBag.CompletedCount = await _context.Appointments.CountAsync(a => a.Status == "مكتمل");

            var recentAppointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.Date)
                .Take(6)
                .ToListAsync();

            return View(recentAppointments);
        }
    }
}
