using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HospitalSystem.Data;
using HospitalSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    public class PatientsController : Controller
    {
        private readonly HospitalContext _context;

        public PatientsController(HospitalContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var patients = _context.Patients.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                patients = patients.Where(p => p.Name.Contains(search) || p.Phone.Contains(search));

            ViewBag.Search = search;
            return View(await patients.OrderByDescending(p => p.RegisteredAt).ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.Appointments!)
                    .ThenInclude(a => a.Doctor)
                .Include(p => p.Appointments!)
                    .ThenInclude(a => a.Prescriptions)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null) return NotFound();
            return View(patient);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Patient patient)
        {
            if (ModelState.IsValid)
            {
                patient.RegisteredAt = DateTime.Now;
                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم إضافة المريض بنجاح";
                return RedirectToAction(nameof(Index));
            }
            return View(patient);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();
            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Patient patient)
        {
            if (id != patient.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(patient);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم تعديل بيانات المريض";
                return RedirectToAction(nameof(Index));
            }
            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient != null)
            {
                _context.Patients.Remove(patient);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم حذف المريض";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
