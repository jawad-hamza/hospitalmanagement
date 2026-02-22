using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Client
{
    public decimal Clientid { get; set; }

    public string? Name { get; set; }

    public string? Address { get; set; }

    public string? PhoneNo { get; set; }

    public string? MobileNo { get; set; }

    public DateTime? SupplierCreationDate { get; set; }

    public string? Nic { get; set; }

    public string? Email { get; set; }

    public decimal? Citycode { get; set; }

    public decimal? Countrycode { get; set; }

    public decimal? Accountid { get; set; }

    public bool? DbStatus { get; set; }

    public bool? ByDefault { get; set; }

    public string? Modifier { get; set; }

    public DateTime? LastModified { get; set; }

    public string? OperationType { get; set; }
}
