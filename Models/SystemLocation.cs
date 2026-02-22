using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class SystemLocation
{
    public decimal SystemLocationId { get; set; }

    public string? SystemLocationName { get; set; }

    public bool? Satus { get; set; }

    public virtual ICollection<SystemRegistration> SystemRegistrations { get; set; } = new List<SystemRegistration>();
}
