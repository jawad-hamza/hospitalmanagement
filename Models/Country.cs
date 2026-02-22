using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Country
{
    public decimal CountryCode { get; set; }

    public string? CountryName { get; set; }

    public bool? DbStatus { get; set; }

    public bool? ByDefault { get; set; }
}
