using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class TestInovice
{
    public string? Name { get; set; }

    public decimal? Age { get; set; }

    public string? Gender { get; set; }

    public decimal TrsId { get; set; }

    public decimal? Amount { get; set; }

    public decimal? NetTotal { get; set; }

    public DateTime? LastModified { get; set; }

    public string? RefTo { get; set; }

    public string? Home { get; set; }

    public string? TestName { get; set; }

    public byte[]? PatientImage { get; set; }

    public byte[]? Qrimage { get; set; }

    public string? Mrn { get; set; }
}
