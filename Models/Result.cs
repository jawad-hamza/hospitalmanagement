using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Result
{
    public decimal TrsId { get; set; }

    public DateTime? DateIn { get; set; }

    public string? ReferBy { get; set; }

    public string? PatientName { get; set; }

    public string? Mrn { get; set; }

    public string? Policy { get; set; }

    public string? UserName { get; set; }

    public string? GroupsName { get; set; }

    public decimal? Amount { get; set; }
}
