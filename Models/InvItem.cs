using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class InvItem
{
    public decimal ItemId { get; set; }

    public string? ItemNo { get; set; }

    public string? ItemName { get; set; }

    public decimal? CategoryId { get; set; }

    public decimal? CompanyId { get; set; }

    public decimal? RecentUnitPrice { get; set; }

    public decimal? Purchaseprice { get; set; }

    public string? Unit { get; set; }

    public decimal? Alertstock { get; set; }

    public decimal? OpeningStock { get; set; }

    public decimal? PackUnit { get; set; }

    public string? Active { get; set; }

    public decimal? LocationId { get; set; }

    public string? Remarks { get; set; }

    public decimal? Saleprice2 { get; set; }

    public decimal? Purchaseprice2 { get; set; }

    public decimal? Usercode { get; set; }

    public decimal? PackingCost { get; set; }

    public DateOnly? Mfgdate { get; set; }

    public DateOnly? Expiry { get; set; }

    public decimal? RetailPrice { get; set; }

    public virtual Location? Location { get; set; }
}
