using System;
using System.Collections.Generic;

namespace TestApp.DBContex;

public partial class TblInvoice
{
    public int InvoiceId { get; set; }

    public int? PatientId { get; set; }

    public decimal? Amount { get; set; }

    public int? PaymentMode { get; set; }

    public int? PaymentStatus { get; set; }

    public DateOnly? Date { get; set; }

    public virtual TblPatient? Patient { get; set; }

    public virtual TblPaymentMode? PaymentModeNavigation { get; set; }

    public virtual TblPaymentStatus? PaymentStatusNavigation { get; set; }
}
