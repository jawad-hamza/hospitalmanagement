using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Transaction
{
    public decimal TrsId { get; set; }

    public decimal? DoctId { get; set; }

    public decimal? PatientId { get; set; }

    public decimal? TestAmount { get; set; }

    public decimal? Discount { get; set; }

    public decimal? NetAmount { get; set; }

    public decimal? UserId { get; set; }

    public DateTime? DateIn { get; set; }

    public string? Remarks { get; set; }

    public string? OperationType { get; set; }

    public DateTime? LastModified { get; set; }

    public decimal? Payment { get; set; }

    public decimal? PolicyId { get; set; }

    public string? Usernameid { get; set; }

    public int? Year { get; set; }

    public virtual Patient? Patient { get; set; }

    public virtual Policy? Policy { get; set; }

    public virtual Login? User { get; set; }
}
