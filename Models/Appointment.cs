using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Appointment
{
    public decimal ApId { get; set; }

    public decimal? PatientId { get; set; }

    public decimal? RefDoctId { get; set; }

    public string? Policy { get; set; }

    public decimal? Fee { get; set; }

    public decimal? Discount { get; set; }

    public decimal? Total { get; set; }

    public decimal? TokenNumber { get; set; }

    public DateTime? TokenDate { get; set; }

    public string? TokenStatus { get; set; }

    public string? PatientStatus { get; set; }

    public string? Remarks { get; set; }

    public decimal? OrgCode { get; set; }

    public string? Bp { get; set; }

    public string? Hr { get; set; }

    public string? ServiceRecord { get; set; }

    public string? Rhfrom { get; set; }

    public decimal? RhtoId { get; set; }

    public decimal? SystemLocId { get; set; }

    public string? SystemMac { get; set; }

    public bool? Served { get; set; }

    public string? UserId { get; set; }
}
