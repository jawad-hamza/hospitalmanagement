using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Advance
{
    public decimal SNo { get; set; }

    public decimal? EmployeeId { get; set; }

    public decimal? CurrentSalary { get; set; }

    public decimal? DaysOff { get; set; }

    public decimal? Advance1 { get; set; }

    public decimal? Deduction { get; set; }

    public decimal? NetSalary { get; set; }

    public string? Status { get; set; }

    public DateTime? Date { get; set; }

    public string? Modifier { get; set; }

    public DateTime? LastModified { get; set; }
}
