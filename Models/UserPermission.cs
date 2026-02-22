using System;
using System.Collections.Generic;

namespace hospitalproject.Models;

public partial class UserPermission
{
    public int PermissionId { get; set; }

    public decimal? UserCode { get; set; }

    public int? FormId { get; set; }

    public string? FormName { get; set; }

    public bool? View { get; set; }

    public bool? Add { get; set; }

    public bool? Update { get; set; }

    public bool? Delete { get; set; }
}
