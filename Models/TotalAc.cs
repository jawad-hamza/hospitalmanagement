using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class TotalAc
{
    public decimal SNo { get; set; }

    public decimal? SaleId { get; set; }

    public decimal? Comession { get; set; }

    public decimal? Tac { get; set; }

    public decimal? Remaining { get; set; }

    public virtual InvSale? Sale { get; set; }
}
