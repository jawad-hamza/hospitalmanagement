using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class City
{
    public decimal CityCode { get; set; }

    public string? CityName { get; set; }

    public bool? DbStatus { get; set; }

    public bool? ByDefault { get; set; }
}
