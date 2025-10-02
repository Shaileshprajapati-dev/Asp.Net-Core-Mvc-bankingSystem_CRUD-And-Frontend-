using System;
using System.Collections.Generic;

namespace bankingSystem.Models;

public partial class AccountType
{
    public int AccountTypeId { get; set; }

    public string TypeCode { get; set; } = null!;

    public string TypeName { get; set; } = null!;

    public decimal? InterestRate { get; set; }

    public decimal? MinBalance { get; set; }

    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();
}
