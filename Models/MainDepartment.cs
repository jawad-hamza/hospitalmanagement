using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class MainDepartment
{
    public int MaidDepartmentId { get; set; }

    public string? MainDepartmentName { get; set; }

    public bool? MainDepartmentStatus { get; set; }
}
