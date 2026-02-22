using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Designation
{
    public int DesignationCode { get; set; }

    public string? DesignationName { get; set; }

    public bool? DbStatus { get; set; }

    public bool? ByDefault { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
