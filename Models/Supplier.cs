using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Supplier
{
    public decimal SupplierId { get; set; }

    public string? Name { get; set; }

    public string? Address { get; set; }

    public string? PhoneNo { get; set; }

    public string? MobileNo { get; set; }

    public DateTime? SupplierCreationDate { get; set; }

    public string Nic { get; set; } = null!;

    public string? Email { get; set; }

    public string? Citycode { get; set; }

    public string? Countrycode { get; set; }

    public decimal? Accountid { get; set; }

    public bool? DbStatus { get; set; }

    public bool? ByDefault { get; set; }

    public string? Modifier { get; set; }

    public DateTime? LastModified { get; set; }

    public string? OperationType { get; set; }
}
