using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Treatment
{
    public decimal Tid { get; set; }

    public decimal? AppId { get; set; }

    public decimal? Pid { get; set; }

    public string? Medicine { get; set; }

    public string? NoOfDays { get; set; }

    public string? Timing { get; set; }

    public string? BeforeMeal { get; set; }

    public string? Remarks { get; set; }
}
