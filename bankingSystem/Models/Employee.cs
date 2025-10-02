using System;
using System.Collections.Generic;

namespace bankingSystem.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string EmployeeCode { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Role { get; set; }

    public int? BranchId { get; set; }

    public DateOnly? HireDate { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Branch? Branch { get; set; }

    public virtual ICollection<KycDocument> KycDocuments { get; set; } = new List<KycDocument>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
