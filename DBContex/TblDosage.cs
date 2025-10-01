using System;
using System.Collections.Generic;

namespace TestApp.DBContex;

public partial class TblDosage
{
    public int DosageId { get; set; }

    public string DosageText { get; set; } = null!;

    public virtual ICollection<TblPrescriptionDetail> TblPrescriptionDetails { get; set; } = new List<TblPrescriptionDetail>();
}
