using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class DepartmentalView
{
    public string? Name { get; set; }

    public string? FatherName { get; set; }

    public decimal? Age { get; set; }

    public string? Home { get; set; }

    public string? Mrn { get; set; }

    public decimal? TokenNumber { get; set; }

    public bool? Executed { get; set; }

    public DateOnly? TokenDate { get; set; }

    public string? Policy { get; set; }
}
