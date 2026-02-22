using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Village
{
    public decimal VillageId { get; set; }

    public string? Name { get; set; }

    public decimal? DistId { get; set; }

    public decimal? TehId { get; set; }

    public string? Status { get; set; }

    public string? Constitency { get; set; }

    public virtual ICollection<Patient> Patients { get; set; } = new List<Patient>();
}
