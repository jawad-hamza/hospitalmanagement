using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class VwLabReport
{
    public decimal TrsDetailId { get; set; }

    public decimal TrsId { get; set; }

    public DateTime? TransactionDate { get; set; }

    public decimal PatientId { get; set; }

    public string? PatientName { get; set; }

    public decimal? DoctorId { get; set; }

    public string? DoctorName { get; set; }

    public decimal? CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public decimal? TestId { get; set; }

    public string? TestName { get; set; }

    public string? TestValue { get; set; }

    public string? LowerLimit { get; set; }

    public string? UpperLimit { get; set; }

    public decimal? TestFee { get; set; }

    public string ResultStatus { get; set; } = null!;
}
