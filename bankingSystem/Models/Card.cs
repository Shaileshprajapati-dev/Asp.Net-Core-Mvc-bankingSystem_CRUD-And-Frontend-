using System;
using System.Collections.Generic;

namespace bankingSystem.Models;

public partial class Card
{
    public int CardId { get; set; }

    public int AccountId { get; set; }

    public string CardNumber { get; set; } = null!;

    public string CardType { get; set; } = null!;

    public string CardHolderName { get; set; } = null!;

    public DateOnly ExpiryDate { get; set; }

    public string? Cvvhash { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? IssuedAt { get; set; }

    public DateTime? BlockedAt { get; set; }

    public virtual Account Account { get; set; } = null!;

    public virtual ICollection<CardTransaction> CardTransactions { get; set; } = new List<CardTransaction>();
}
