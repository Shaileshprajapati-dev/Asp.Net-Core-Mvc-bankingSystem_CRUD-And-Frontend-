using System;
using System.Collections.Generic;

namespace bankingSystem.Models;

public partial class Beneficiary
{
    public int BeneficiaryId { get; set; }

    public int CustomerId { get; set; }

    public string BeneficiaryName { get; set; } = null!;

    public string BeneficiaryAccountNumber { get; set; } = null!;

    public string? BeneficiaryIfsc { get; set; }

    public string? BankName { get; set; }

    public string? Nickname { get; set; }

    public bool? IsVerified { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Customer Customer { get; set; } = null!;
}
