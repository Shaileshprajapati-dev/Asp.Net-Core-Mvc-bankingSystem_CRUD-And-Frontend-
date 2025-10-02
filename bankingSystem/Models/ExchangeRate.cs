using System;
using System.Collections.Generic;

namespace bankingSystem.Models;

public partial class ExchangeRate
{
    public int RateId { get; set; }

    public string FromCurrency { get; set; } = null!;

    public string ToCurrency { get; set; } = null!;

    public decimal Rate { get; set; }

    public DateTime? EffectiveAt { get; set; }
}
