using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bankingSystem.Models
{
    public partial class FixedDeposit
    {
        [Key]
        public int Fdid { get; set; }

        [Required]
        [Display(Name = "Account")]
        public int AccountId { get; set; }

        [Required]
        [Display(Name = "FD Account Number")]
        public string FdaccountNumber { get; set; } = null!;

        [Required]
        [Display(Name = "Amount")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Interest Rate (%)")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal InterestRate { get; set; }

        [Required]
        [Display(Name = "Start Date")]
        public DateOnly StartDate { get; set; }

        [Required]
        [Display(Name = "Maturity Date")]
        public DateOnly MaturityDate { get; set; }

        [Display(Name = "Status")]
        public string? Status { get; set; }

        [Display(Name = "Created At")]
        public DateTime? CreatedAt { get; set; }

        public virtual Account Account { get; set; } = null!;
    }
}
