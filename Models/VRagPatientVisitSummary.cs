using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class VRagPatientVisitSummary
{
    public decimal ApId { get; set; }

    public decimal PatientId { get; set; }

    public string? Mrn { get; set; }

    public string? Gender { get; set; }

    public decimal? Age { get; set; }

    public string? Policy { get; set; }

    public decimal? DoctorId { get; set; }

    public string? DoctorName { get; set; }

    public string? Specialization { get; set; }

    public DateTime? TokenDate { get; set; }

    public string? PatientStatus { get; set; }

    public string? Remarks { get; set; }

    public string? Bp { get; set; }

    public string? Hr { get; set; }

    public string? ServiceRecord { get; set; }

    public bool? Served { get; set; }

    public string? RagText { get; set; }
}
