namespace TestApp.Models
{
    public class PrescriptionPrintVM
    {
        public string ClinicName { get; set; } = "खेतमर क्लिनिक";
        public string ClinicAddress { get; set; } = "आगाशिवनगर, कराड";

        public List<DoctorVM> Doctors { get; set; } = new();
        public string PatientName { get; set; }
        public DateOnly Date { get; set; }
        public string? Diagnosis { get; set; }
        public string? Notes { get; set; }
        public List<PrescriptionPrintDetailVM> Medicines { get; set; } = new();
    }
}
