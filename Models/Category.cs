using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class Category
{
    public decimal CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public virtual ICollection<Test> Tests { get; set; } = new List<Test>();
}
