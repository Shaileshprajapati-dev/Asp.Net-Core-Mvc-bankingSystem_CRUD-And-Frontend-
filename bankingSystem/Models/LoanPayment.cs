using System;
using System.Collections.Generic;

namespace bankingSystem.Models;

public partial class LoanPayment
{
    public long LoanPaymentId { get; set; }

    public int LoanId { get; set; }

    public DateTime? PaymentDate { get; set; }

    public decimal AmountPaid { get; set; }

    public decimal? PrincipalPart { get; set; }

    public decimal? InterestPart { get; set; }

    public decimal? BalanceAfter { get; set; }

    public string? PaymentMode { get; set; }

    public virtual Loan Loan { get; set; } = null!;
}
