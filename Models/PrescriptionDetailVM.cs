namespace TestApp.Models
{
    public class PrescriptionDetailVM
    {
        public int MedicineId { get; set; }
        public int DosageId { get; set; }
        public int FrequencyId { get; set; }
        public int Quantity { get; set; }
        public string Duration { get; set; }
        public string Instructions { get; set; }
    }
}
