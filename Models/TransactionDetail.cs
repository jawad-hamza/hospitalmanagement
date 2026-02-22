using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class TransactionDetail
{
    public decimal TrsDetailId { get; set; }

    public decimal? TrsId { get; set; }

    public decimal? TestId { get; set; }

    public string? TestName { get; set; }

    public string? TestValue { get; set; }

    public string? UpperLimit { get; set; }

    public string? LowerLimit { get; set; }

    public decimal? Amount { get; set; }

    public decimal? Discount { get; set; }

    public decimal? NetTotal { get; set; }

    public decimal? AppxDays { get; set; }

    public decimal? AppxHours { get; set; }

    public decimal? AppxMinuts { get; set; }

    public string? Remarks { get; set; }

    public string? Status { get; set; }

    public DateTime? LastModified { get; set; }

    public decimal? DeptId { get; set; }

    public string? Group { get; set; }

    public string? Modifier { get; set; }

    public bool? Executed { get; set; }

    public int? TestDept { get; set; }
}
