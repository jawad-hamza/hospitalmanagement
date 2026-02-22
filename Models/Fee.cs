using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Fee
{
    public decimal FeeId { get; set; }

    public decimal? TestId { get; set; }

    public decimal? PolicyId { get; set; }

    public decimal? TestFee { get; set; }

    public decimal? HiF { get; set; }

    public string? Status { get; set; }
}
