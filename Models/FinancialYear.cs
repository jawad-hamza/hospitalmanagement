using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class FinancialYear
{
    public int FinancialYearId { get; set; }

    public string? Year { get; set; }

    public string? YearName { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? Status { get; set; }

    public string? DefaultStatus { get; set; }

    public bool? Lock { get; set; }
}
