using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Vehicle
{
    public decimal Vehicleid { get; set; }

    public string? RegistrationNo { get; set; }

    public string? Modifier { get; set; }

    public string? LastModified { get; set; }
}
