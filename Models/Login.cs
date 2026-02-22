using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Login
{
    public decimal UserCode { get; set; }

    public string? Id { get; set; }

    public string? Password { get; set; }

    public string? Name { get; set; }

    public string? Access { get; set; }

    public int? MainDeptId { get; set; }

    public string? Type { get; set; }

    public int? DefaultRefer { get; set; }

    public string? DefaultPrinter { get; set; }

    public bool Files { get; set; }

    public bool Edit { get; set; }

    public bool Tasks { get; set; }

    public bool Setup { get; set; }

    public bool Hr { get; set; }

    public bool Reports { get; set; }

    public bool Reception { get; set; }

    public bool Pathology { get; set; }

    public bool Radiology { get; set; }

    public bool Doctor { get; set; }

    public bool Pharmacy { get; set; }

    public bool UserAccounts { get; set; }

    public bool Help { get; set; }

    public virtual ICollection<Patient> Patients { get; set; } = new List<Patient>();

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
