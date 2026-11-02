
using Microsoft.EntityFrameworkCore;
using OnlineBankingSystem.Models;

namespace OnlineBankingSystem.Data
{
    // =========================================================
    // BANKING DATABASE CONTEXT
    //
    // This class is responsible for connecting our ASP.NET
    // Core application with the OnlineBankingDB database.
    //
    // Later, DbSet properties will be added here for:
    // Customer
    // Account
    // Transaction
    // ServiceRequest
    // etc.
    // =========================================================

    public class BankingDbContext : DbContext
    {
        // =====================================================
        // CONSTRUCTOR : DbContextOptions contains the database configuration
        // that we register in Program.cs.
        // =====================================================

        public BankingDbContext(DbContextOptions<BankingDbContext> options): base(options)
        {

        }
          // TABLES
        public DbSet<Customer> Customers { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        
          // BANK ACCOUNTS TABLE
        public DbSet<BankAccount> BankAccounts { get; set; }

        // BANK TRANSACTION TABLE
        public DbSet<BankTransaction> BankTransactions { get; set; }

        // CHEQUE BOOK REQUESTS TABLE
        public DbSet<ChequeBookRequest> ChequeBookRequests { get; set; }
 
        // ADDRESS CHANGE REQUESTS TABLE
        public DbSet<AddressChangeRequest> AddressChangeRequests { get; set; }

        // STOP PAYMENT REQUESTS TABLE
        public DbSet<StopPaymentRequest> StopPaymentRequests { get; set; }


        // DATABASE CONFIGURATION
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // USER → BANK ACCOUNTS
            modelBuilder.Entity<BankAccount>()
                .HasOne(account => account.ApplicationUser)
                .WithMany(user => user.BankAccounts)
                .HasForeignKey( account => account.ApplicationUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // UNIQUE ACCOUNT NUMBER
            modelBuilder.Entity<BankAccount>()
                .HasIndex(account => account.AccountNumber)
                .IsUnique();

            // MONEY PRECISION
            modelBuilder.Entity<BankAccount>()
                .Property(account => account.Balance)
                .HasPrecision(18, 2);

            // BANK ACCOUNT -> TRANSACTION RELATIONSHIP
            // One BankAccount has many BankTransactions
            modelBuilder.Entity<BankTransaction>()
                .HasOne(transaction => transaction.BankAccount)
                .WithMany(account => account.Transactions)
                .HasForeignKey(transaction => transaction.BankAccountId)
                .OnDelete(DeleteBehavior.Cascade);

            // TRANSACTION AMOUNT PRECISION
            modelBuilder.Entity<BankTransaction>()
                .Property(transaction => transaction.Amount)
                .HasPrecision(18, 2);

            // BALANCE AFTER TRANSACTION PRECISION
            modelBuilder.Entity<BankTransaction>()
                .Property(transaction => transaction.BalanceAfterTransaction)
                .HasPrecision(18, 2);

            // CHEQUE BOOK REQUEST RELATIONSHIP
            // BankAccount 1 ---> Many ChequeBookRequests
            modelBuilder.Entity<ChequeBookRequest>()
                .HasOne(request => request.BankAccount)
                .WithMany(account => account.ChequeBookRequests)
                .HasForeignKey(request => request.BankAccountId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================================
            // ADDRESS CHANGE REQUEST RELATIONSHIP
            // BankAccount 1 ---> Many AddressChangeRequests
            // ============================================
            modelBuilder.Entity<AddressChangeRequest>()
                .HasOne(request => request.BankAccount)
                .WithMany(account => account.AddressChangeRequests)
                .HasForeignKey(request => request.BankAccountId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================================
            // STOP PAYMENT REQUEST RELATIONSHIP
            // BankAccount 1 ---> Many StopPaymentRequests
            // ============================================
            modelBuilder.Entity<StopPaymentRequest>()
                .HasOne(request => request.BankAccount)
                .WithMany(account => account.StopPaymentRequests)
                .HasForeignKey(request => request.BankAccountId)
                .OnDelete(DeleteBehavior.Cascade);


        }

    }
}

