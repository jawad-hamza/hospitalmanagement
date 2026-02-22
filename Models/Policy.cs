using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Policy
{
    public decimal Pid { get; set; }

    public string? Pname { get; set; }

    public string? Color { get; set; }

    public decimal? Fee { get; set; }

    public decimal? PercentageTest { get; set; }

    public decimal? OldPolicyId { get; set; }

    public bool? IsChangeable { get; set; }

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
