using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestApp.DBContex;
using TestApp.Models;
using TestApp.Services;

namespace TestApp.Controllers
{
    [Authorize]
    public class PrintPrescriptionController : Controller
    {
        private readonly ClinicContext _context;

        public PrintPrescriptionController(ClinicContext context)
        {
            _context = context;
        }

        // 1️⃣ Razor View
        // This just loads the HTML page (PrescriptionPrint.cshtml)
        [HttpGet("PrintPrescription/View/{prescriptionId}")]
        public IActionResult PrescriptionPrint(int prescriptionId)
        {
            ViewData["PrescriptionId"] = prescriptionId; // pass to view
            return View("PrescriptionPrint");
        }

        // 2️⃣ JSON Data (for AJAX fetch in view)
        [HttpGet("PrintPrescription/Data/{prescriptionId}")]
        public async Task<IActionResult> GetPrescriptionData(int prescriptionId)
        {
            var prescription = await _context.TblPrescriptions
                .Include(p => p.TblPrescriptionDetails)
                .FirstOrDefaultAsync(p => p.PrescriptionId == prescriptionId);

            if (prescription == null) return NotFound();

            var patient = await _context.TblPatients
                .FirstOrDefaultAsync(p => p.PatientId == prescription.PatientId);

            var doctors = await _context.TblDoctors.Take(3)
                .Select(d=> new {
                    name = d.Name,
                    qualification=d.Qualification,
                    specialization=d.Specialization
                   })
                .ToListAsync();

            var data = new
            {
                clinicName = "खेतमर क्लिनिक",
                clinicAddress = "आगाशिवनगर, कराड",
                doctors,
                patientName = patient?.Name ?? "Unknown",
                date = (prescription.Date ?? DateOnly.FromDateTime(DateTime.Now))
                        .ToString("dd/MM/yyyy"),
                diagnosis = prescription.Diagnosis,
                notes = prescription.Notes,
                medicines = await _context.TblPrescriptionDetails
                    .Where(d => d.PrescriptionId == prescription.PrescriptionId)
                    .Select(d => new
                    {
                        medicineName = _context.TblMedicines
                            .Where(m => m.MedicineId == d.MedicineId)
                            .Select(m => m.MedicineName)
                            .FirstOrDefault(),
                        content = _context.TblMedicines
                            .Where(m => m.MedicineId == d.MedicineId)
                            .Select(m => m.Content)
                            .FirstOrDefault(),
                        frequency = _context.TblFrequencies
                            .Where(f => f.FrequencyId == d.Frequency)
                            .Select(f => f.FrequencyText)
                            .FirstOrDefault(),
                        dosage = _context.TblDosages
                            .Where(x => x.DosageId == d.Dosage)
                            .Select(x => x.DosageText)
                            .FirstOrDefault(),
                        quantity = d.Quantity ?? 0,
                        duration = d.Duration,
                        instructions = d.Instructions
                    }).ToListAsync()
            };

            return Json(data);
        }
    }
}
