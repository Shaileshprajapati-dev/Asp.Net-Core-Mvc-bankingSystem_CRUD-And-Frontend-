using System;
using System.Collections.Generic;

namespace bankingSystem.Models;

public partial class User
{
    public int UserId { get; set; }

    public int? CustomerId { get; set; }

    public int? EmployeeId { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? PasswordSalt { get; set; }

    public bool? IsLocked { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Employee? Employee { get; set; }

    public virtual ICollection<PasswordReset> PasswordResets { get; set; } = new List<PasswordReset>();
}
