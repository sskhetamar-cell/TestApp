using System;
using System.Collections.Generic;

namespace TestApp.DBContex;

public partial class TblPaymentMode
{
    public int PaymentId { get; set; }

    public string? Mode { get; set; }

    public virtual ICollection<TblInvoice> TblInvoices { get; set; } = new List<TblInvoice>();
}
