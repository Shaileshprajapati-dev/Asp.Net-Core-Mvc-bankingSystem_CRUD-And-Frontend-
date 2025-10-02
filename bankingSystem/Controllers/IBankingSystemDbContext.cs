using Microsoft.EntityFrameworkCore;

namespace bankingSystem.Models
{
    public interface IBankingSystemDbContext
    {
        DbSet<Account> Accounts { get; init; }
        DbSet<FixedDeposit> FixedDeposits { get; init; }
        DbSet<Transaction> Transactions { get; init; }

        void Deconstruct(out DbSet<Account> Accounts, out DbSet<FixedDeposit> FixedDeposits, out DbSet<Transaction> Transactions);
        bool Equals(BankingSystemDbContext? other);
        bool Equals(DbContext? other);
        bool Equals(object? obj);
        int GetHashCode();
        string ToString();
    }
}