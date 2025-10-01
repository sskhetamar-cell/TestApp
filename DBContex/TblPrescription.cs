using System;
using System.Collections.Generic;

namespace TestApp.DBContex;

public partial class TblPrescription
{
    public int PrescriptionId { get; set; }

    public int? DoctorId { get; set; }

    public DateOnly? Date { get; set; }

    public string? Diagnosis { get; set; }

    public string? Notes { get; set; }

    public int? PatientId { get; set; }

    public virtual TblDoctor? Doctor { get; set; }

    public virtual TblPatient? Patient { get; set; }

    public virtual ICollection<TblPrescriptionDetail> TblPrescriptionDetails { get; set; } = new List<TblPrescriptionDetail>();
}
