namespace TestApp.Models
{
    public class PatientVM
    {
        public int PatientId { get; set; }

        public string? Name { get; set; }

        public string? Gender { get; set; }

        public DateOnly? Dob { get; set; }

        public string? Contact { get; set; }

        public string? Address { get; set; }

        public string? Email { get; set; }

        public string? MedicalHistory { get; set; }

        public int? Age { get; set; }

        public decimal? Weight { get; set; }

    }
}
