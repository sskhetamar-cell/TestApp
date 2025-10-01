using System;
using System.Collections.Generic;

namespace TestApp.DBContex;

public partial class TblMedicine
{
    public int MedicineId { get; set; }

    public string MedicineName { get; set; } = null!;

    public string? Content { get; set; }

    public int? Stock { get; set; }

    public string? Strength { get; set; }

    public int? MedicineType { get; set; }

    public int? Category { get; set; }

    public string? Notes { get; set; }

    public virtual TblCategory? CategoryNavigation { get; set; }

    public virtual TblMedicineType? MedicineTypeNavigation { get; set; }

    public virtual ICollection<TblPrescriptionDetail> TblPrescriptionDetails { get; set; } = new List<TblPrescriptionDetail>();
}
