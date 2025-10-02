using System;
using System.Collections.Generic;

namespace bankingSystem.Models;

public partial class Loan
{
    public int LoanId { get; set; }

    public int CustomerId { get; set; }

    public string LoanType { get; set; } = null!;

    public decimal PrincipalAmount { get; set; }

    public decimal InterestRate { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int TermMonths { get; set; }

    public decimal OutstandingAmount { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<LoanPayment> LoanPayments { get; set; } = new List<LoanPayment>();
}
