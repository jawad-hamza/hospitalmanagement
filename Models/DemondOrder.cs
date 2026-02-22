using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class DemondOrder
{
    public decimal Orderid { get; set; }

    public DateTime? OrderDate { get; set; }

    public string? DealingPerson { get; set; }

    public string? Category { get; set; }

    public string? Status { get; set; }

    public decimal? NetTotal { get; set; }

    public string? Department { get; set; }
}
