using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class InvSaledItem
{
    public decimal EntryId { get; set; }

    public decimal SaleId { get; set; }

    public decimal ItemId { get; set; }

    public string? ItemName { get; set; }

    public string? Sno { get; set; }

    public decimal? Qty { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? UnitSalePrice { get; set; }

    public decimal? Discount { get; set; }

    public string? SaleType { get; set; }

    public string? Particulars { get; set; }

    public string? Warranty { get; set; }

    public decimal? NetPrice { get; set; }

    public virtual InvSale Sale { get; set; } = null!;
}
