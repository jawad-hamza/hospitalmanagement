using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class ReportPortal
{
    public decimal TrsId { get; set; }

    public string? Name { get; set; }

    public string? Remarks { get; set; }

    public string? Age { get; set; }

    public string? Mrn { get; set; }

    public string? Tests { get; set; }

    public DateOnly? Date { get; set; }

    public decimal? PolicyId { get; set; }

    public decimal? DeptId { get; set; }

    public bool? Executed { get; set; }

    public string? RefBy { get; set; }

    public string? Phone { get; set; }

    public string? Gender { get; set; }

    public string? Home { get; set; }
}
