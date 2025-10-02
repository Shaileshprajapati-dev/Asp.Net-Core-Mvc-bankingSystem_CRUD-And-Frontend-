using System;
using System.Collections.Generic;

namespace bankingSystem.Models;

public partial class KycDocument
{
    public int KycId { get; set; }

    public int CustomerId { get; set; }

    public string DocumentType { get; set; } = null!;

    public string DocumentNumber { get; set; } = null!;

    public string? DocumentFilePath { get; set; }

    public int? VerifiedBy { get; set; }

    public DateTime? VerifiedAt { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Employee? VerifiedByNavigation { get; set; }
}
