using System;
using System.Collections.Generic;

namespace TestApp.DBContex;

public partial class TblFrequency
{
    public int FrequencyId { get; set; }

    public string FrequencyText { get; set; } = null!;

    public virtual ICollection<TblPrescriptionDetail> TblPrescriptionDetails { get; set; } = new List<TblPrescriptionDetail>();
}
