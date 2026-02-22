using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Account
{
    public decimal Autokey { get; set; }

    public decimal AccountId { get; set; }

    public string? Title { get; set; }

    public string? Parentnode { get; set; }

    public DateTime? AcDate { get; set; }

    public decimal? AcType { get; set; }

    public string? Bankname { get; set; }

    public string? Bankaccountnumber { get; set; }

    public string? Bankaddress { get; set; }

    public string? OperationType { get; set; }

    public string? Modifier { get; set; }

    public DateTime? LastModified { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public string? Descn { get; set; }

    public string? City { get; set; }

    public string? Country { get; set; }

    public string? Mobile { get; set; }

    public string? NicNo { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<Voucher> Vouchers { get; set; } = new List<Voucher>();
}
