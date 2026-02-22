using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Voucher
{
    public decimal SNo { get; set; }

    public DateTime? TrDate { get; set; }

    public decimal Accountid { get; set; }

    public string? Vouchertype { get; set; }

    public string? Particulars { get; set; }

    public decimal? Debit { get; set; }

    public decimal? Credit { get; set; }

    public string? PurchaseId { get; set; }

    public decimal? Expensetypeid { get; set; }

    public string? Modifier { get; set; }

    public DateTime? LastModified { get; set; }

    public virtual Account Account { get; set; } = null!;
}
