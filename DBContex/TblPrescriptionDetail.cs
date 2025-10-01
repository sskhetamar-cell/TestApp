using System;
using System.Collections.Generic;

namespace TestApp.DBContex;

public partial class TblPrescriptionDetail
{
    public int PrescriptionDetailId { get; set; }

    public int? PrescriptionId { get; set; }

    public int? MedicineId { get; set; }

    public int? Quantity { get; set; }

    public string? Instructions { get; set; }

    public int? Dosage { get; set; }

    public int? Frequency { get; set; }

    public string? Duration { get; set; }

    public virtual TblDosage? DosageNavigation { get; set; }

    public virtual TblFrequency? FrequencyNavigation { get; set; }

    public virtual TblMedicine? Medicine { get; set; }

    public virtual TblPrescription? Prescription { get; set; }
}
