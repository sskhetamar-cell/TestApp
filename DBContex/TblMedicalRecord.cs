using System;
using System.Collections.Generic;

namespace TestApp.DBContex;

public partial class TblMedicalRecord
{
    public int RecordId { get; set; }

    public int? PatientId { get; set; }

    public int? DoctorId { get; set; }

    public DateOnly? DateOfVisit { get; set; }

    public string? Observations { get; set; }

    public string? Reports { get; set; }

    public virtual TblDoctor? Doctor { get; set; }

    public virtual TblPatient? Patient { get; set; }
}
