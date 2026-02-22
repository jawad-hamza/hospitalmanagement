using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Doctor
{
    public decimal DoctorId { get; set; }

    public string? Name { get; set; }

    public string? Specialization { get; set; }

    public string? Phone { get; set; }

    public string? EMail { get; set; }

    public string? Address { get; set; }

    public bool? Status { get; set; }

    public int? Fee { get; set; }
}
