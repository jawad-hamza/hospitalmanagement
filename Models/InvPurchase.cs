using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class InvPurchase
{
    public decimal PurchaseId { get; set; }

    public decimal SupplierId { get; set; }

    public DateTime? PurchaseDate { get; set; }

    public string? Modifier { get; set; }

    public DateTime? LastModified { get; set; }

    public string? DealingPerson { get; set; }

    public string? OrderOrpurchase { get; set; }

    public decimal? Payment { get; set; }

    public decimal? Commesion { get; set; }

    public bool? Posted { get; set; }

    public virtual ICollection<InvPurchasedItem> InvPurchasedItems { get; set; } = new List<InvPurchasedItem>();
}
