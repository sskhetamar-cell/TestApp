namespace TestApp.Models
{
    public class DoctorVM
    {
        public int DoctorId { get; set; }

        public string? Name { get; set; }

        public string? Specialization { get; set; }

        public string? Contact { get; set; }

        public string Email { get; set; } = null!;

        public string? Qualification { get; set; }

        public string? AvailabilitySchedule { get; set; }

        public string Password { get; set; } = null!;

    }
}
