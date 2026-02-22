using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class InvOrderItem
{
    public decimal EntryId { get; set; }

    public decimal Vid { get; set; }

    public decimal ItemId { get; set; }

    public string? ItemName { get; set; }

    public string? Sno { get; set; }

    public decimal? Qty { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? UnitSalePrice { get; set; }

    public decimal? Discount { get; set; }

    public DateTime? Date { get; set; }

    public string? Modifier { get; set; }

    public string? LastModified { get; set; }

    public decimal? NetPrice { get; set; }

    public virtual InvOrder VidNavigation { get; set; } = null!;
}
