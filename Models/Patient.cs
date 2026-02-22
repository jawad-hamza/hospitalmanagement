using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Patient
{
    public decimal PatientId { get; set; }

    public string? Name { get; set; }

    public string? FatherName { get; set; }

    public string? Phone { get; set; }

    public string? Home { get; set; }

    public decimal? Age { get; set; }

    public string? Gender { get; set; }

    public string? Email { get; set; }

    public decimal? DoctId { get; set; }

    public decimal? OperId { get; set; }

    public DateTime? DateIn { get; set; }

    public string? OperationType { get; set; }

    public string? Status { get; set; }

    public string? Remarks { get; set; }

    public string? Cnic { get; set; }

    public string? Policy { get; set; }

    public string? Color { get; set; }

    public decimal? VillId { get; set; }

    public DateOnly? Dob { get; set; }

    public string? Mrn { get; set; }

    public decimal? DisttId { get; set; }

    public decimal? TehId { get; set; }

    public byte[]? PatientImage { get; set; }

    public byte[]? Qrimage { get; set; }

    public string? Address { get; set; }

    public virtual Login? Oper { get; set; }

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public virtual Village? Vill { get; set; }
}
