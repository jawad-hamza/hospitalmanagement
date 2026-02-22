using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class UserLog
{
    public decimal LogId { get; set; }

    public string? Name { get; set; }

    public string? Username { get; set; }

    public string? Password { get; set; }

    public DateTime? LogTime { get; set; }

    public string? Status { get; set; }
}
