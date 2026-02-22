using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class InvPurchasedItem
{
    public decimal EntryId { get; set; }

    public decimal? PurchaseId { get; set; }

    public decimal? ItemId { get; set; }

    public string? ItemName { get; set; }

    public string? Sno { get; set; }

    public decimal? Qty { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? Discount { get; set; }

    public string? PurchaseType { get; set; }

    public string? Warranty { get; set; }

    public string? Quality { get; set; }

    public decimal? NetPrice { get; set; }

    public string? BatchNo { get; set; }

    public DateOnly? Expiry { get; set; }

    public decimal? Bonus { get; set; }

    public decimal? Margin { get; set; }

    public virtual InvPurchase? Purchase { get; set; }
}
