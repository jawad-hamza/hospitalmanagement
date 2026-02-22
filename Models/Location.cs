using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Location
{
    public decimal LocId { get; set; }

    public string? LocName { get; set; }

    public virtual ICollection<InvItem> InvItems { get; set; } = new List<InvItem>();
}
