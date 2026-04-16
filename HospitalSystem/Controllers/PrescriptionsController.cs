using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using HospitalSystem.Data;
using HospitalSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    public class PrescriptionsController : Controller
    {
        private readonly HospitalContext _context;

        public PrescriptionsController(HospitalContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var prescriptions = await _context.Prescriptions
                .Include(p => p.Appointment)
                    .ThenInclude(a => a!.Patient)
                .Include(p => p.Appointment)
                    .ThenInclude(a => a!.Doctor)
                .OrderByDescending(p => p.IssuedAt)
                .ToListAsync();
            return View(prescriptions);
        }

        private void PopulateDropdowns(int? appointmentId = null)
        {
            var appointments = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Select(a => new {
                    a.Id,
                    Display = a.Patient!.Name + " - " + a.Doctor!.Name + " (" + a.Date.ToString("dd/MM/yyyy") + ")"
                }).ToList();

            ViewBag.AppointmentId = new SelectList(appointments, "Id", "Display", appointmentId);
        }

        public IActionResult Create(int? appointmentId)
        {
            PopulateDropdowns(appointmentId);
            var prescription = new Prescription();
            if (appointmentId.HasValue) prescription.AppointmentId = appointmentId.Value;
            return View(prescription);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Prescription prescription)
        {
            if (ModelState.IsValid)
            {
                prescription.IssuedAt = DateTime.Now;
                _context.Prescriptions.Add(prescription);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم إضافة الوصفة الطبية بنجاح";
                return RedirectToAction(nameof(Index));
            }
            PopulateDropdowns(prescription.AppointmentId);
            return View(prescription);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var prescription = await _context.Prescriptions.FindAsync(id);
            if (prescription == null) return NotFound();
            PopulateDropdowns(prescription.AppointmentId);
            return View(prescription);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Prescription prescription)
        {
            if (id != prescription.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(prescription);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم تعديل الوصفة الطبية";
                return RedirectToAction(nameof(Index));
            }
            PopulateDropdowns(prescription.AppointmentId);
            return View(prescription);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var prescription = await _context.Prescriptions.FindAsync(id);
            if (prescription != null)
            {
                _context.Prescriptions.Remove(prescription);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم حذف الوصفة";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
