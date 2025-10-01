using System;
using System.Collections.Generic;

namespace TestApp.DBContex;

public partial class TblAuditLog
{
    public int LogId { get; set; }

    public string? ControllerName { get; set; }

    public string? ActionName { get; set; }

    public string? TableName { get; set; }

    public string? OperationType { get; set; }

    public string? ChangedData { get; set; }

    public string? ChangedBy { get; set; }

    public DateTime? ChangedDate { get; set; }

    public string? Ipaddress { get; set; }

    public string? Remarks { get; set; }
}
