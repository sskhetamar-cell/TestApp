using System;
using System.Collections.Generic;

namespace TestApp.DBContex;

public partial class TblDoctor
{
    public int DoctorId { get; set; }

    public string? Name { get; set; }

    public string? Specialization { get; set; }

    public string? Contact { get; set; }

    public string Email { get; set; } = null!;

    public string? Qualification { get; set; }

    public string? AvailabilitySchedule { get; set; }

    public string Password { get; set; } = null!;

    public virtual ICollection<TblMedicalRecord> TblMedicalRecords { get; set; } = new List<TblMedicalRecord>();

    public virtual ICollection<TblPrescription> TblPrescriptions { get; set; } = new List<TblPrescription>();
}
