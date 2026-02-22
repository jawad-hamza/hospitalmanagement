using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class InvOrder
{
    public decimal Vid { get; set; }

    public DateTime? SaleDate { get; set; }

    public string? Modifier { get; set; }

    public DateTime? LastModified { get; set; }

    public string? DealingPerson { get; set; }

    public string? OrderOrInvoice { get; set; }

    public decimal? Payment { get; set; }

    public decimal? CustommerId { get; set; }

    public decimal? Commesion { get; set; }

    public virtual ICollection<InvOrderItem> InvOrderItems { get; set; } = new List<InvOrderItem>();
}
