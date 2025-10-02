using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace bankingSystem.Models;

public partial class Transaction
{
    [Key]
    public long TransactionId { get; set; }

    public string? TransactionRef { get; set; }

    public int AccountId { get; set; }

    public string TransactionType { get; set; } = null!;

    public decimal Amount { get; set; }

    public decimal? BalanceAfter { get; set; }

    public int? RelatedAccountId { get; set; }

    public string? Channel { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public virtual Account Account { get; set; } = null!;
}
