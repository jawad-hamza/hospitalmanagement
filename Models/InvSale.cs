using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class InvSale
{
    public decimal SaleId { get; set; }

    public decimal? ClientId { get; set; }

    public DateTime? SaleDate { get; set; }

    public string? Modifier { get; set; }

    public DateTime? LastModified { get; set; }

    public string? DealingPerson { get; set; }

    public string? OrderOrInvoice { get; set; }

    public decimal? Payment { get; set; }

    public decimal? CustommerId { get; set; }

    public decimal? Commesion { get; set; }

    public bool? Posted { get; set; }

    public virtual ICollection<InvSaledItem> InvSaledItems { get; set; } = new List<InvSaledItem>();

    public virtual ICollection<TotalAc> TotalAcs { get; set; } = new List<TotalAc>();
}
