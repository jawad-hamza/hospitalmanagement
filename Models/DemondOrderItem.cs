using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class DemondOrderItem
{
    public decimal Id { get; set; }

    public decimal? Orderid { get; set; }

    public string? Department { get; set; }

    public string? ItemName { get; set; }

    public decimal? Quantity { get; set; }

    public decimal? Unitprice { get; set; }

    public decimal? NetPrice { get; set; }
}
