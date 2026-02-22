using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class PatientList
{
    public decimal ApId { get; set; }

    public decimal PatientId { get; set; }

    public string? Name { get; set; }

    public string? Mrn { get; set; }

    public string? DoctorName { get; set; }

    public string? Policy { get; set; }

    public decimal? Fee { get; set; }

    public decimal? TokenNumber { get; set; }

    public DateOnly? TokenDate { get; set; }

    public string? Home { get; set; }

    public string? Gender { get; set; }

    public decimal? Age { get; set; }

    public string? Email { get; set; }

    public decimal? DoctId { get; set; }

    public decimal? OperId { get; set; }

    public string? Status { get; set; }

    public string? Cnic { get; set; }

    public string? Expr1 { get; set; }

    public decimal? VillId { get; set; }
}
