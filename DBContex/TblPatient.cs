using System;
using System.Collections.Generic;

namespace TestApp.DBContex;

public partial class TblPatient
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

    public virtual ICollection<TblInvoice> TblInvoices { get; set; } = new List<TblInvoice>();

    public virtual ICollection<TblMedicalRecord> TblMedicalRecords { get; set; } = new List<TblMedicalRecord>();

    public virtual ICollection<TblPrescription> TblPrescriptions { get; set; } = new List<TblPrescription>();
}
