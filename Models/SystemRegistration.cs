using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class SystemRegistration
{
    public decimal SregId { get; set; }

    public string? SystemNam { get; set; }

    public string? SystemMac { get; set; }

    public string? RegDate { get; set; }

    public string? RegBy { get; set; }

    public string? Status { get; set; }

    public decimal? SystemLocationId { get; set; }

    public string? License { get; set; }

    public virtual SystemLocation? SystemLocation { get; set; }
}
