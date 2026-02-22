using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Group
{
    public decimal GroupId { get; set; }

    public string? Name { get; set; }

    public string? Discreption { get; set; }

    public decimal? DeptId { get; set; }
}
