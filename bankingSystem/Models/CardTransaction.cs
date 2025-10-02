using System;
using System.Collections.Generic;

namespace bankingSystem.Models;

public partial class CardTransaction
{
    public long CardTransactionId { get; set; }

    public int CardId { get; set; }

    public string? TransactionRef { get; set; }

    public decimal Amount { get; set; }

    public string? MerchantName { get; set; }

    public string? MerchantCategory { get; set; }

    public DateTime? TransactionDate { get; set; }

    public string? Status { get; set; }

    public virtual Card Card { get; set; } = null!;
}
