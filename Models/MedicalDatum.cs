using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class MedicalDatum
{
    public decimal Mdid { get; set; }

    public decimal? PatientId { get; set; }

    public decimal? AppId { get; set; }

    public string? History { get; set; }

    public string? Examination { get; set; }

    public string? Diagnose { get; set; }

    public string? Intervention { get; set; }

    public string? Plan { get; set; }

    public string? Treatment { get; set; }

    public DateTime? CheckupDate { get; set; }

    public string? Status { get; set; }

    public string? Remarks { get; set; }

    public bool? Antinatel { get; set; }

    public DateOnly? Lmp { get; set; }

    public DateOnly? Edd { get; set; }

    public string? Weeks { get; set; }

    public string? Gravidity { get; set; }

    public string? Parity { get; set; }

    public string? TestRecom { get; set; }

    public string? AntRemarks { get; set; }

    public bool? Delivery { get; set; }

    public string? DeliveryType { get; set; }

    public string? BabyGender { get; set; }

    public string? AC { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public string? Complications { get; set; }

    public string? DeliveryRemarks { get; set; }

    public string? TreatedBy { get; set; }

    public string? Misc { get; set; }
}
