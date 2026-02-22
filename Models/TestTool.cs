using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class TestTool
{
    public decimal ToolId { get; set; }

    public string? ToolName { get; set; }

    public virtual ICollection<Test> Tests { get; set; } = new List<Test>();
}
