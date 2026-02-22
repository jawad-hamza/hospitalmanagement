using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class VRagClinicalNote
{
    public decimal Mdid { get; set; }

    public decimal? PatientId { get; set; }

    public decimal? AppId { get; set; }

    public DateTime? CheckupDate { get; set; }

    public string? RagText { get; set; }
}
