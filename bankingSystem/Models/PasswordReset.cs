using System;
using System.Collections.Generic;

namespace bankingSystem.Models;

public partial class PasswordReset
{
    public Guid ResetId { get; set; }

    public int UserId { get; set; }

    public string ResetToken { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }

    public bool? Used { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
