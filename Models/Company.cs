using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Company
{
    public decimal CompanyId { get; set; }

    public string? CompanyName { get; set; }

    public string? PhoneNo { get; set; }

    public string? Address { get; set; }
}
