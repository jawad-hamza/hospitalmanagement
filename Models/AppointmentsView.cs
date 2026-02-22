using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class AppointmentsView
{
    public string? Name { get; set; }

    public string? Mrn { get; set; }

    public string? ReferDoctor { get; set; }

    public string? Policy { get; set; }

    public decimal? Fees { get; set; }

    public decimal? Discounts { get; set; }

    public decimal? Totals { get; set; }

    public decimal? TokenNumber { get; set; }

    public DateOnly? TokenDate { get; set; }

    public string? TokenStatus { get; set; }

    public string? PatientStatus { get; set; }

    public string? Remarks { get; set; }

    public string? Bp { get; set; }

    public string? Hr { get; set; }

    public string? ServiceRecord { get; set; }

    public string? Rhfrom { get; set; }

    public decimal? RhtoId { get; set; }

    public decimal? SystemLocId { get; set; }

    public string? SystemMac { get; set; }

    public bool? Served { get; set; }

    public string? UserId { get; set; }

    public string? Expr1 { get; set; }

    public decimal? RefDoctId { get; set; }

    public decimal? PatientId { get; set; }

    public decimal ApId { get; set; }

    public decimal DoctorId { get; set; }
}
