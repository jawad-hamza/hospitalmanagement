using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class TestsSummaryPolicywise
{
    public int Year { get; set; }

    public string? Date { get; set; }

    public decimal? PolicyId { get; set; }

    public string? PolicyName { get; set; }

    public string? TestsName { get; set; }

    public int? NumberofTest { get; set; }

    public decimal? Amount { get; set; }

    public string? Department { get; set; }
}
