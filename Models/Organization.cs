using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Organization
{
    public decimal OrgCode { get; set; }

    public string? OrgName { get; set; }

    public string? OrgAddress { get; set; }

    public string? OrgPhone1 { get; set; }

    public string? OrgPhone2 { get; set; }

    public string? OrgCell { get; set; }

    public string? OrgEmail { get; set; }

    public string? OrgSite { get; set; }

    public byte[]? OrgPic { get; set; }

    public byte[]? OrgLogo { get; set; }

    public string? ShortCode { get; set; }

    public decimal? DefaultFee { get; set; }

    public string? DefaultPrints { get; set; }

    public string? DefaultPage { get; set; }

    public string? OrgPhone { get; set; }
}
