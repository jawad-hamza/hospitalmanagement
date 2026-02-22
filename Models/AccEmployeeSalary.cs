using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class AccEmployeeSalary
{
    public decimal SalaryId { get; set; }

    public decimal? EmployeeId { get; set; }

    public decimal? Dayoff { get; set; }

    public DateTime? IssueDate { get; set; }

    public decimal? CurrentSalary { get; set; }

    public decimal? Deduction { get; set; }

    public string? DeductionReason { get; set; }

    public decimal? AdvanceRemains { get; set; }

    public decimal? NetSalary { get; set; }

    public string? Modifier { get; set; }

    public DateTime? LastModified { get; set; }

    public virtual Employee? Employee { get; set; }
}
