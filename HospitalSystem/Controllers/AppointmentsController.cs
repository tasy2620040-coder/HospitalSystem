using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using HospitalSystem.Data;
using HospitalSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly HospitalContext _context;

        public AppointmentsController(HospitalContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? status)
        {
            var appointments = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
                appointments = appointments.Where(a => a.Status == status);

            ViewBag.Status = status;
            return View(await appointments.OrderByDescending(a => a.Date).ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Prescriptions)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null) return NotFound();
            return View(appointment);
        }

        private void PopulateDropdowns(int? patientId = null, int? doctorId = null)
        {
            ViewBag.PatientId = new SelectList(_context.Patients.OrderBy(p => p.Name), "Id", "Name", patientId);
            ViewBag.DoctorId = new SelectList(_context.Doctors.OrderBy(d => d.Name), "Id", "Name", doctorId);
            ViewBag.Statuses = new SelectList(new[] { "مجدول", "مكتمل", "ملغي" });
        }

        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم إضافة الموعد بنجاح";
                return RedirectToAction(nameof(Index));
            }
            PopulateDropdowns(appointment.PatientId, appointment.DoctorId);
            return View(appointment);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return NotFound();
            PopulateDropdowns(appointment.PatientId, appointment.DoctorId);
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Appointment appointment)
        {
            if (id != appointment.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(appointment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم تعديل الموعد";
                return RedirectToAction(nameof(Index));
            }
            PopulateDropdowns(appointment.PatientId, appointment.DoctorId);
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment != null)
            {
                _context.Appointments.Remove(appointment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم حذف الموعد";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
