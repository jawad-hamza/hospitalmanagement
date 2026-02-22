using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Employee
{
    public decimal EmployeeId { get; set; }

    public string? Name { get; set; }

    public string? FatherHusbandName { get; set; }

    public string? Nic { get; set; }

    public int? Designation { get; set; }

    public string? Mobile { get; set; }

    public string? Address { get; set; }

    public decimal? EmployeeSalary { get; set; }

    public decimal? PerDay { get; set; }

    public decimal? Grade { get; set; }

    public string? Status { get; set; }

    public decimal? Dpt { get; set; }

    public string? Blood { get; set; }

    public string? EmergencyContact { get; set; }

    public int? Bps { get; set; }

    public byte[]? Picture { get; set; }

    public byte[]? Signautres { get; set; }

    public byte[]? Qr { get; set; }

    public DateOnly? Issue { get; set; }

    public DateOnly? Expiry { get; set; }

    public virtual ICollection<AccEmployeeSalary> AccEmployeeSalaries { get; set; } = new List<AccEmployeeSalary>();

    public virtual Designation? DesignationNavigation { get; set; }
}
