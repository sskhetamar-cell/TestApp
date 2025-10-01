using System;
using System.Collections.Generic;

namespace TestApp.DBContex;

public partial class TblMedicineType
{
    public int TypeId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<TblMedicine> TblMedicines { get; set; } = new List<TblMedicine>();
}
