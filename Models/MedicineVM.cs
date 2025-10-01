using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using TestApp.DBContex;

namespace TestApp.Models
{
    public class MedicineVM
    {
        public int MedicineId { get; set; }

        public string MedicineName { get; set; } = null!;

        public string? Content { get; set; }

        public int? Stock { get; set; }

        public string? Strength { get; set; }
        [Required]
        public int? MedicineType { get; set; }
        [Required]
        public int? Category { get; set; }

        public string? Notes { get; set; }
        public List<SelectListItem>? TypeList { get; set; }
        public List<SelectListItem>? CategoryList { get; set; }

    }
}
