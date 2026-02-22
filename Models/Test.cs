using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Test
{
    public decimal TestId { get; set; }

    public string? TestName { get; set; }

    public decimal? TestFee { get; set; }

    public string? LoweLimitr { get; set; }

    public string? UpperLimit { get; set; }

    public decimal? ApproxDays { get; set; }

    public decimal? ApproxHour { get; set; }

    public decimal? ApproxMinut { get; set; }

    public string? Remarks { get; set; }

    public string? Status { get; set; }

    public decimal? DeptId { get; set; }

    public decimal? CatId { get; set; }

    public decimal? TestToolId { get; set; }

    public string? Groups { get; set; }

    public bool? Display { get; set; }

    public bool? DisplayOnReport { get; set; }

    public int? Gsort { get; set; }

    public int? MainDeptId { get; set; }

    public virtual Category? Cat { get; set; }

    public virtual TestTool? TestTool { get; set; }
}
