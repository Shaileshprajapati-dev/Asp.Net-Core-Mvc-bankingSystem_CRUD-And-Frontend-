using System;
using System.Collections.Generic;

namespace bankingSystem.Models;

public partial class AuditLog
{
    public long AuditId { get; set; }

    public string EntityName { get; set; } = null!;

    public string? EntityId { get; set; }

    public string Action { get; set; } = null!;

    public string? PerformedBy { get; set; }

    public int? PerformedById { get; set; }

    public string? Details { get; set; }

    public DateTime? CreatedAt { get; set; }
}
