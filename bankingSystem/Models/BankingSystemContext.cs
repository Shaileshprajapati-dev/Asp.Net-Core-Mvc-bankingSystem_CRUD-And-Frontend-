using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace bankingSystem.Models;

public partial class BankingSystemDbContext : DbContext
{
    public BankingSystemDbContext()
    {
    }

    public BankingSystemDbContext(DbContextOptions<BankingSystemDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<AccountType> AccountTypes { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Beneficiary> Beneficiaries { get; set; }

    public virtual DbSet<Branch> Branches { get; set; }

    public virtual DbSet<Card> Cards { get; set; }

    public virtual DbSet<CardTransaction> CardTransactions { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<ExchangeRate> ExchangeRates { get; set; }

    public virtual DbSet<FixedDeposit> FixedDeposits { get; set; }

    public virtual DbSet<KycDocument> KycDocuments { get; set; }

    public virtual DbSet<Loan> Loans { get; set; }

    public virtual DbSet<LoanPayment> LoanPayments { get; set; }

    public virtual DbSet<PasswordReset> PasswordResets { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("server=DESKTOP-P9FFV7K; database=BankingSystem; trusted_connection=true; TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.AccountId).HasName("PK__Accounts__349DA5A6015FF3ED");

            entity.HasIndex(e => e.CustomerId, "IX_Accounts_CustomerId");

            entity.HasIndex(e => e.AccountNumber, "UQ__Accounts__BE2ACD6FFC7CE96B").IsUnique();

            entity.Property(e => e.AccountNumber).HasMaxLength(50);
            entity.Property(e => e.Balance)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasDefaultValue("INR");
            entity.Property(e => e.OpenDate).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("Active");

            entity.HasOne(d => d.AccountType).WithMany(p => p.Accounts)
                .HasForeignKey(d => d.AccountTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Accounts_AccountTypes");

            entity.HasOne(d => d.Branch).WithMany(p => p.Accounts)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("FK_Accounts_Branches");

            entity.HasOne(d => d.Customer).WithMany(p => p.Accounts)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Accounts_Customers");
        });

        modelBuilder.Entity<AccountType>(entity =>
        {
            entity.HasKey(e => e.AccountTypeId).HasName("PK__AccountT__8F9585AFB021537E");

            entity.HasIndex(e => e.TypeCode, "UQ__AccountT__3E1CDC7C4F643F66").IsUnique();

            entity.Property(e => e.InterestRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.MinBalance)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TypeCode).HasMaxLength(50);
            entity.Property(e => e.TypeName).HasMaxLength(100);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.AuditId).HasName("PK__AuditLog__A17F2398879C9102");

            entity.Property(e => e.Action).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.EntityId).HasMaxLength(100);
            entity.Property(e => e.EntityName).HasMaxLength(100);
            entity.Property(e => e.PerformedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<Beneficiary>(entity =>
        {
            entity.HasKey(e => e.BeneficiaryId).HasName("PK__Benefici__3FBA95F5A4444BD5");

            entity.HasIndex(e => e.CustomerId, "IX_Beneficiaries_CustomerId");

            entity.Property(e => e.BankName).HasMaxLength(200);
            entity.Property(e => e.BeneficiaryAccountNumber).HasMaxLength(50);
            entity.Property(e => e.BeneficiaryIfsc)
                .HasMaxLength(20)
                .HasColumnName("BeneficiaryIFSC");
            entity.Property(e => e.BeneficiaryName).HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsVerified).HasDefaultValue(false);
            entity.Property(e => e.Nickname).HasMaxLength(100);

            entity.HasOne(d => d.Customer).WithMany(p => p.Beneficiaries)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Beneficiaries_Customers");
        });

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.HasKey(e => e.BranchId).HasName("PK__Branches__A1682FC5DB6BA09A");

            entity.HasIndex(e => e.IfscCode, "UQ__Branches__00EF9F3F151DDD60").IsUnique();

            entity.HasIndex(e => e.BranchCode, "UQ__Branches__1C61B8887C97CE1C").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(400);
            entity.Property(e => e.BranchCode).HasMaxLength(20);
            entity.Property(e => e.BranchName).HasMaxLength(200);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IfscCode)
                .HasMaxLength(20)
                .HasColumnName("IFSC_Code");
            entity.Property(e => e.Phone).HasMaxLength(30);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.State).HasMaxLength(100);
        });

        modelBuilder.Entity<Card>(entity =>
        {
            entity.HasKey(e => e.CardId).HasName("PK__Cards__55FECDAE75F73118");

            entity.HasIndex(e => e.AccountId, "IX_Cards_AccountId");

            entity.HasIndex(e => e.CardNumber, "UQ__Cards__A4E9FFE98759516D").IsUnique();

            entity.Property(e => e.CardHolderName).HasMaxLength(200);
            entity.Property(e => e.CardNumber).HasMaxLength(20);
            entity.Property(e => e.CardType).HasMaxLength(20);
            entity.Property(e => e.Cvvhash)
                .HasMaxLength(255)
                .HasColumnName("CVVHash");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IssuedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Account).WithMany(p => p.Cards)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cards_Accounts");
        });

        modelBuilder.Entity<CardTransaction>(entity =>
        {
            entity.HasKey(e => e.CardTransactionId).HasName("PK__CardTran__2F4D4C8A4ADA555A");

            entity.HasIndex(e => e.CardId, "IX_CardTransactions_CardId");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MerchantCategory).HasMaxLength(100);
            entity.Property(e => e.MerchantName).HasMaxLength(255);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Completed");
            entity.Property(e => e.TransactionDate).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.TransactionRef).HasMaxLength(100);

            entity.HasOne(d => d.Card).WithMany(p => p.CardTransactions)
                .HasForeignKey(d => d.CardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CardTransactions_Cards");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64D89174FFD4");

            entity.HasIndex(e => e.Phone, "UQ__Customer__5C7E359EEF678ADC").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Customer__A9D105348988EF67").IsUnique();

            entity.HasIndex(e => e.NationalId, "UQ__Customer__E9AA32FA27B165CF").IsUnique();

            entity.Property(e => e.AddressLine1).HasMaxLength(255);
            entity.Property(e => e.AddressLine2).HasMaxLength(255);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Country)
                .HasMaxLength(100)
                .HasDefaultValue("India");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.NationalId).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(30);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.State).HasMaxLength(100);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04F11FF68AC6D");

            entity.HasIndex(e => e.EmployeeCode, "UQ__Employee__1F642548CF9E98F4").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Employee__A9D10534A7082D28").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.EmployeeCode).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(30);
            entity.Property(e => e.Role).HasMaxLength(100);

            entity.HasOne(d => d.Branch).WithMany(p => p.Employees)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("FK_Employees_Branches");
        });

        modelBuilder.Entity<ExchangeRate>(entity =>
        {
            entity.HasKey(e => e.RateId).HasName("PK__Exchange__58A7CF5C1DE5B79B");

            entity.HasIndex(e => new { e.FromCurrency, e.ToCurrency, e.EffectiveAt }, "UX_ExchangeRates_FromTo_Effective").IsUnique();

            entity.Property(e => e.EffectiveAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.FromCurrency).HasMaxLength(10);
            entity.Property(e => e.Rate).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ToCurrency).HasMaxLength(10);
        });

        modelBuilder.Entity<FixedDeposit>(entity =>
        {
            entity.HasKey(e => e.Fdid).HasName("PK__FixedDep__90B104F466DBF8CB");

            entity.HasIndex(e => e.FdaccountNumber, "UQ__FixedDep__7DB811481E660F8D").IsUnique();

            entity.Property(e => e.Fdid).HasColumnName("FDId");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.FdaccountNumber)
                .HasMaxLength(50)
                .HasColumnName("FDAccountNumber");
            entity.Property(e => e.InterestRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Active");

            entity.HasOne(d => d.Account).WithMany(p => p.FixedDeposits)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FixedDeposits_Accounts");
        });

        modelBuilder.Entity<KycDocument>(entity =>
        {
            entity.HasKey(e => e.KycId).HasName("PK__KycDocum__58CB43CE38DEE138");

            entity.HasIndex(e => e.CustomerId, "IX_KycDocuments_CustomerId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.DocumentFilePath).HasMaxLength(500);
            entity.Property(e => e.DocumentNumber).HasMaxLength(100);
            entity.Property(e => e.DocumentType).HasMaxLength(100);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.Customer).WithMany(p => p.KycDocuments)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_KycDocuments_Customers");

            entity.HasOne(d => d.VerifiedByNavigation).WithMany(p => p.KycDocuments)
                .HasForeignKey(d => d.VerifiedBy)
                .HasConstraintName("FK_KycDocuments_Employees");
        });

        modelBuilder.Entity<Loan>(entity =>
        {
            entity.HasKey(e => e.LoanId).HasName("PK__Loans__4F5AD4576B4BFF56");

            entity.HasIndex(e => e.CustomerId, "IX_Loans_CustomerId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.InterestRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.LoanType).HasMaxLength(100);
            entity.Property(e => e.OutstandingAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PrincipalAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Active");

            entity.HasOne(d => d.Customer).WithMany(p => p.Loans)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Loans_Customers");
        });

        modelBuilder.Entity<LoanPayment>(entity =>
        {
            entity.HasKey(e => e.LoanPaymentId).HasName("PK__LoanPaym__5BA74D7CB7A75E7D");

            entity.HasIndex(e => e.LoanId, "IX_LoanPayments_LoanId");

            entity.Property(e => e.AmountPaid).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.BalanceAfter).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.InterestPart).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PaymentDate).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.PaymentMode).HasMaxLength(50);
            entity.Property(e => e.PrincipalPart).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Loan).WithMany(p => p.LoanPayments)
                .HasForeignKey(d => d.LoanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LoanPayments_Loans");
        });

        modelBuilder.Entity<PasswordReset>(entity =>
        {
            entity.HasKey(e => e.ResetId).HasName("PK__Password__783CF04DCF4FFDC2");

            entity.Property(e => e.ResetId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ResetToken).HasMaxLength(500);
            entity.Property(e => e.Used).HasDefaultValue(false);

            entity.HasOne(d => d.User).WithMany(p => p.PasswordResets)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PasswordResets_Users");
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__Transact__55433A6B8FAFFE25");

            entity.HasIndex(e => e.AccountId, "IX_Transactions_AccountId");

            entity.HasIndex(e => e.CreatedAt, "IX_Transactions_CreatedAt");

            entity.HasIndex(e => e.TransactionRef, "UQ__Transact__81F5352384ECC0B5").IsUnique();

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.BalanceAfter).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Channel).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.TransactionRef).HasMaxLength(100);
            entity.Property(e => e.TransactionType).HasMaxLength(50);

            entity.HasOne(d => d.Account).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transactions_Accounts");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CC72EBB4D");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E4607867B2").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsLocked).HasDefaultValue(false);
            entity.Property(e => e.PasswordHash).HasMaxLength(500);
            entity.Property(e => e.PasswordSalt).HasMaxLength(500);
            entity.Property(e => e.Username).HasMaxLength(200);

            entity.HasOne(d => d.Customer).WithMany(p => p.Users)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_Users_Customers");

            entity.HasOne(d => d.Employee).WithMany(p => p.Users)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_Users_Employees");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
