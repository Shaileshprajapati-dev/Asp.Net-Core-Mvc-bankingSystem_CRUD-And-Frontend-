using Microsoft.EntityFrameworkCore;

namespace bankingSystem.Models
{

    public class BankingDbContext : DbContext
    {
        internal object Loans;

        public BankingDbContext(DbContextOptions<BankingDbContext> options) : base(options) { }
        
    
        public DbSet<ContactForm> ContactForms { get; set; }
        public DbSet<AccountType> AccountTypes { get; set; } = null!;
        public DbSet<Account> Accounts { get; set; } = null!;
        public object Beneficiaries { get; internal set; }
        public object Customers { get; internal set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<AccountType>()
                .HasMany(a => a.Accounts)
                .WithOne(a => a.AccountType)
                .HasForeignKey(a => a.AccountTypeId);
        }
    }
}
