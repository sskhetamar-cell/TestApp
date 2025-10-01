using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TestApp.Models
{
    public class PrescriptionFormVM
    {

        [Required(ErrorMessage = "Patient is required")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Doctor is required")]
        public int DoctorId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        public string? Diagnosis { get; set; }
        public string? Notes { get; set; }

        public List<PrescriptionDetailVM> Details { get; set; } = new();
    }
}
