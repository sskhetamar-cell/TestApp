using System;
using System.Collections.Generic;

namespace TestApp.DBContex;

public partial class TblCategory
{
    public int CategoryId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<TblMedicine> TblMedicines { get; set; } = new List<TblMedicine>();
}
