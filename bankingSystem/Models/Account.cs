using System;
using System.Collections.Generic;

namespace bankingSystem.Models;

public partial class Account
{
    public int AccountId { get; set; }

    public string AccountNumber { get; set; } = null!;

    public int CustomerId { get; set; }

    public int AccountTypeId { get; set; }

    public int? BranchId { get; set; }

    public decimal? Balance { get; set; }

    public string? Currency { get; set; }

    public DateTime? OpenDate { get; set; }

    public DateTime? CloseDate { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual AccountType AccountType { get; set; } = null!;

    public virtual Branch? Branch { get; set; }

    public virtual ICollection<Card> Cards { get; set; } = new List<Card>();

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<FixedDeposit> FixedDeposits { get; set; } = new List<FixedDeposit>();

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
