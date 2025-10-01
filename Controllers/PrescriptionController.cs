using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using TestApp.DBContex;
using TestApp.Models;
using TestApp.Services;

namespace TestApp.Controllers
{
    [Authorize]
    public class PrescriptionController : Controller
    {
        private readonly ClinicContext _ctx;

        public PrescriptionController(ClinicContext ctx)
        {
            _ctx = ctx;
        }

        // GET: Create form
        [HttpGet]
        public IActionResult Create()
        {
            var vm = new PrescriptionFormVM
            {
                Date = DateTime.Today
            };
            return View(vm);
        }

        // GET: Dropdown data
        [HttpGet]
        public async Task<IActionResult> GetDropdownData()
        {
            var data = new
            {
             Doctors = await _ctx.TblDoctors
                    .Select(d => new { doctorId = d.DoctorId, doctorName = d.Name })
                    .ToListAsync(),

            Patients = await _ctx.TblPatients
                .Select(p => new { patientId = p.PatientId, patientName = p.Name })
                .ToListAsync(),


            Medicines = await _ctx.TblMedicines
                    .Select(m => new { m.MedicineId, m.MedicineName })
                    .ToListAsync(),

                Dosages = await _ctx.TblDosages
                    .Select(d => new { d.DosageId, d.DosageText })
                    .ToListAsync(),

                Frequencies = await _ctx.TblFrequencies
                    .Select(f => new { f.FrequencyId, f.FrequencyText })
                    .ToListAsync()
            };

            return Json(new
            {
                doctors = await _ctx.TblDoctors
         .Select(d => new { doctorId = d.DoctorId, doctorName = d.Name })
         .ToListAsync(),

                patients = await _ctx.TblPatients
         .Select(p => new { patientId = p.PatientId, patientName = p.Name })
         .ToListAsync(),

                medicines = await _ctx.TblMedicines
         .Select(m => new { medicineId = m.MedicineId, medicineName = m.MedicineName })
         .ToListAsync(),

                dosages = await _ctx.TblDosages
         .Select(d => new { dosageId = d.DosageId, dosageText = d.DosageText })
         .ToListAsync(),

                frequencies = await _ctx.TblFrequencies
         .Select(f => new { frequencyId = f.FrequencyId, frequencyText = f.FrequencyText })
         .ToListAsync()
            });

        }

        // POST: Create prescription
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create([FromBody] PrescriptionFormVM model)
        {
            if (model == null)
                return Json(new { success = false, message = "Invalid data" });

            if (model.DoctorId == 0 || model.PatientId == 0)
                return Json(new { success = false, message = "Please select Doctor and Patient" });

            var prescription = new TblPrescription
            {
                DoctorId = model.DoctorId,
                PatientId = model.PatientId,
                Date = DateOnly.FromDateTime(model.Date),
                Diagnosis = model.Diagnosis,
                Notes = model.Notes,
                TblPrescriptionDetails = new List<TblPrescriptionDetail>()
            };

            if (model.Details != null && model.Details.Any())
            {
                foreach (var detail in model.Details)
                {
                    prescription.TblPrescriptionDetails.Add(new TblPrescriptionDetail
                    {
                        MedicineId = detail.MedicineId,
                        Dosage = detail.DosageId,
                        Frequency = detail.FrequencyId,
                        Quantity = detail.Quantity,
                        Duration = detail.Duration,
                        Instructions = detail.Instructions
                    });
                }
            }

            _ctx.TblPrescriptions.Add(prescription);
            await _ctx.SaveChangesAsync();

            return Json(new { success = true, prescriptionId = prescription.PrescriptionId });
        }


    }


}
