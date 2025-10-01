using System;
using System.Collections.Generic;

namespace TestApp.DBContex;

public partial class TblPaymentStatus
{
    public int StatusId { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<TblInvoice> TblInvoices { get; set; } = new List<TblInvoice>();
}
