
using Microsoft.EntityFrameworkCore;
using OnlineBankingSystem.Data;
using OnlineBankingSystem.DTOs.BankAccount;
using OnlineBankingSystem.DTOs.ChequeBookRequest;
using OnlineBankingSystem.DTOs.AddressChangeRequest;
using OnlineBankingSystem.DTOs.StopPaymentRequest;
using OnlineBankingSystem.Exceptions;
using OnlineBankingSystem.Models;

namespace OnlineBankingSystem.Services
{
    public class BankAccountService
    {
        private readonly BankingDbContext _context;

        public BankAccountService(BankingDbContext context)
        {
            _context = context;
        }

        // =========================================================
        // CREATE BANK ACCOUNT
        // =========================================================
        public async Task<BankAccountDto> CreateAccount(
            CreateBankAccountDto dto,
            int userId)
        {
            if (dto == null)
                throw new BadRequestException("Account details are required.");

            if (userId <= 0)
                throw new BadRequestException("Invalid user.");

            var userExists = await _context.ApplicationUsers
                .AnyAsync(u => u.Id == userId);

            if (!userExists)
                throw new NotFoundException("Application user not found.");

            if (dto.InitialBalance < 0)
                throw new BadRequestException(
                    "Initial balance cannot be negative.");

            if (string.IsNullOrWhiteSpace(dto.AccountType))
                throw new BadRequestException("Account type is required.");

            var accountType = dto.AccountType.Trim();

            if (accountType.Equals(
                "Savings", StringComparison.OrdinalIgnoreCase))
            {
                accountType = "Savings";
            }
            else if (accountType.Equals(
                "Current", StringComparison.OrdinalIgnoreCase))
            {
                accountType = "Current";
            }
            else
            {
                throw new BadRequestException(
                    "Account type must be Savings or Current.");
            }

            string accountNumber;

            do
            {
                accountNumber = Random.Shared
                    .Next(100000000, 1000000000)
                    .ToString();
            }
            while (await _context.BankAccounts
                .AnyAsync(a => a.AccountNumber == accountNumber));

            var createdAt = DateTime.UtcNow;

            var account = new BankAccount
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                Balance = dto.InitialBalance,
                Status = "Active",
                CreatedAt = createdAt,
                ApplicationUserId = userId
            };

            // Save the account and its initial transaction atomically.
            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                _context.BankAccounts.Add(account);
                await _context.SaveChangesAsync();

                if (account.Balance > 0)
                {
                    var initialTransaction = new BankTransaction
                    {
                        BankAccountId = account.Id,
                        TransactionType = "Initial Deposit",
                        Amount = account.Balance,
                        BalanceAfterTransaction = account.Balance,
                        TransactionDate = createdAt
                    };

                    _context.BankTransactions.Add(initialTransaction);
                    await _context.SaveChangesAsync();
                }

                await dbTransaction.CommitAsync();
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }

            return new BankAccountDto
            {
                Id = account.Id,
                AccountNumber = account.AccountNumber,
                AccountType = account.AccountType,
                Balance = account.Balance,
                Status = account.Status,
                CreatedAt = account.CreatedAt
            };
        }

        // =========================================================
        // GET MY ACCOUNTS
        // =========================================================
        public async Task<List<BankAccountDto>> GetMyAccounts(int userId)
        {
            return await _context.BankAccounts
                .AsNoTracking()
                .Where(a => a.ApplicationUserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new BankAccountDto
                {
                    Id = a.Id,
                    AccountNumber = a.AccountNumber,
                    AccountType = a.AccountType,
                    Balance = a.Balance,
                    Status = a.Status,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();
        }

        // =========================================================
        // GET BALANCE
        // =========================================================
        public async Task<BalanceDto> GetBalance(
            string accountNumber,
            int userId)
        {
            accountNumber = ValidateAccountNumber(accountNumber);

            var account = await _context.BankAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a =>
                    a.AccountNumber == accountNumber &&
                    a.ApplicationUserId == userId);

            if (account == null)
                throw new NotFoundException("Bank account not found.");

            return new BalanceDto
            {
                AccountNumber = account.AccountNumber,
                Balance = account.Balance,
                Status = account.Status
            };
        }

        // =========================================================
        // DEPOSIT MONEY
        // =========================================================
        public async Task<TransactionResponseDto> Deposit(
            string accountNumber,
            decimal amount,
            int userId)
        {
            accountNumber = ValidateAccountNumber(accountNumber);

            if (amount <= 0)
                throw new BadRequestException(
                    "Deposit amount must be greater than zero.");

            var account = await _context.BankAccounts
                .FirstOrDefaultAsync(a =>
                    a.AccountNumber == accountNumber &&
                    a.ApplicationUserId == userId);

            if (account == null)
                throw new NotFoundException("Bank account not found.");

            EnsureAccountIsActive(account.Status);

            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                account.Balance += amount;

                var transactionDate = DateTime.UtcNow;

                var bankTransaction = new BankTransaction
                {
                    BankAccountId = account.Id,
                    TransactionType = "Deposit",
                    Amount = amount,
                    BalanceAfterTransaction = account.Balance,
                    TransactionDate = transactionDate
                };

                _context.BankTransactions.Add(bankTransaction);

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return new TransactionResponseDto
                {
                    AccountNumber = account.AccountNumber,
                    TransactionType = "Deposit",
                    Amount = amount,
                    Balance = account.Balance,
                    TransactionDate = transactionDate
                };
            }
            catch (DbUpdateConcurrencyException)
            {
                await dbTransaction.RollbackAsync();

                throw new BadRequestException(
                    "The account balance changed during this deposit. " +
                    "Please retry the operation.");
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }

        // =========================================================
        // WITHDRAW MONEY
        // =========================================================
        public async Task<TransactionResponseDto> Withdraw(
            string accountNumber,
            decimal amount,
            int userId)
        {
            accountNumber = ValidateAccountNumber(accountNumber);

            if (amount <= 0)
                throw new BadRequestException(
                    "Withdrawal amount must be greater than zero.");

            var account = await _context.BankAccounts
                .FirstOrDefaultAsync(a =>
                    a.AccountNumber == accountNumber &&
                    a.ApplicationUserId == userId);

            if (account == null)
                throw new NotFoundException("Bank account not found.");

            EnsureAccountIsActive(account.Status);

            if (account.Balance < amount)
                throw new BadRequestException("Insufficient balance.");

            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                account.Balance -= amount;

                var transactionDate = DateTime.UtcNow;

                var bankTransaction = new BankTransaction
                {
                    BankAccountId = account.Id,
                    TransactionType = "Withdrawal",
                    Amount = amount,
                    BalanceAfterTransaction = account.Balance,
                    TransactionDate = transactionDate
                };

                _context.BankTransactions.Add(bankTransaction);

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return new TransactionResponseDto
                {
                    AccountNumber = account.AccountNumber,
                    TransactionType = "Withdrawal",
                    Amount = amount,
                    Balance = account.Balance,
                    TransactionDate = transactionDate
                };
            }
            catch (DbUpdateConcurrencyException)
            {
                await dbTransaction.RollbackAsync();

                throw new BadRequestException(
                    "The account balance changed during this withdrawal. " +
                    "Please check your balance and try again.");
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }

        // =========================================================
        // GET TRANSACTION HISTORY
        // =========================================================
        public async Task<List<TransactionHistoryDto>> GetTransactionHistory(
            string accountNumber,
            int userId)
        {
            accountNumber = ValidateAccountNumber(accountNumber);

            var account = await _context.BankAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a =>
                    a.AccountNumber == accountNumber &&
                    a.ApplicationUserId == userId);

            if (account == null)
                throw new NotFoundException("Bank account not found.");

            return await _context.BankTransactions
                .AsNoTracking()
                .Where(t => t.BankAccountId == account.Id)
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.Id)
                .Select(t => new TransactionHistoryDto
                {
                    TransactionId = t.Id,
                    AccountNumber = account.AccountNumber,
                    TransactionType = t.TransactionType,
                    Amount = t.Amount,
                    BalanceAfterTransaction = t.BalanceAfterTransaction,
                    TransactionDate = t.TransactionDate
                })
                .ToListAsync();
        }

        // =========================================================
        // TRANSFER MONEY
        // =========================================================
        public async Task TransferMoney(
            string fromAccountNumber,
            string toAccountNumber,
            decimal amount,
            int userId)
        {
            fromAccountNumber = ValidateAccountNumber(
                fromAccountNumber, "Sender account number is required.");

            toAccountNumber = ValidateAccountNumber(
                toAccountNumber, "Receiver account number is required.");

            if (amount <= 0)
                throw new BadRequestException(
                    "Transfer amount must be greater than zero.");

            if (string.Equals(
                fromAccountNumber,
                toAccountNumber,
                StringComparison.Ordinal))
            {
                throw new BadRequestException(
                    "Sender and receiver accounts cannot be the same.");
            }

            var senderAccount = await _context.BankAccounts
                .FirstOrDefaultAsync(a =>
                    a.AccountNumber == fromAccountNumber &&
                    a.ApplicationUserId == userId);

            if (senderAccount == null)
                throw new NotFoundException(
                    "Sender bank account not found.");

            EnsureAccountIsActive(senderAccount.Status);

            var receiverAccount = await _context.BankAccounts
                .FirstOrDefaultAsync(a =>
                    a.AccountNumber == toAccountNumber);

            if (receiverAccount == null)
                throw new NotFoundException(
                    "Receiver bank account not found.");

            EnsureAccountIsActive(receiverAccount.Status);

            if (senderAccount.Balance < amount)
                throw new BadRequestException("Insufficient balance.");

            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                senderAccount.Balance -= amount;
                receiverAccount.Balance += amount;

                var transactionDate = DateTime.UtcNow;

                var debitTransaction = new BankTransaction
                {
                    BankAccountId = senderAccount.Id,
                    TransactionType = "Transfer Debit",
                    Amount = amount,
                    BalanceAfterTransaction = senderAccount.Balance,
                    TransactionDate = transactionDate
                };

                var creditTransaction = new BankTransaction
                {
                    BankAccountId = receiverAccount.Id,
                    TransactionType = "Transfer Credit",
                    Amount = amount,
                    BalanceAfterTransaction = receiverAccount.Balance,
                    TransactionDate = transactionDate
                };

                _context.BankTransactions.AddRange(
                    debitTransaction,
                    creditTransaction);

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                await dbTransaction.RollbackAsync();

                throw new BadRequestException(
                    "The transfer could not be completed because an " +
                    "account changed at the same time. Please retry.");
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }

        // =========================================================
        // GET MONTHLY STATEMENT
        // =========================================================
        public async Task<BankStatementDto> GetMonthlyStatement(
            string accountNumber,
            int year,
            int month,
            int userId)
        {
            accountNumber = ValidateAccountNumber(accountNumber);
            ValidateStatementYear(year);

            if (month < 1 || month > 12)
                throw new BadRequestException(
                    "Month must be between 1 and 12.");

            var account = await GetOwnedAccount(accountNumber, userId);

            var fromDate = new DateTime(year, month, 1);
            var toDate = fromDate.AddMonths(1);

            return await BuildStatement(
                account,
                fromDate,
                toDate);
        }

        // =========================================================
        // GET ANNUAL STATEMENT
        // =========================================================
        public async Task<BankStatementDto> GetAnnualStatement(
            string accountNumber,
            int userId,
            int year)
        {
            accountNumber = ValidateAccountNumber(accountNumber);
            ValidateStatementYear(year);

            var account = await GetOwnedAccount(accountNumber, userId);

            var fromDate = new DateTime(year, 1, 1);
            var toDate = fromDate.AddYears(1);

            return await BuildStatement(
                account,
                fromDate,
                toDate);
        }

        // =========================================================
        // BUILD MONTHLY OR ANNUAL STATEMENT
        // =========================================================
        private async Task<BankStatementDto> BuildStatement(
            BankAccount account,
            DateTime fromDate,
            DateTime toDate)
        {
            var transactions = await _context.BankTransactions
                .AsNoTracking()
                .Where(t =>
                    t.BankAccountId == account.Id &&
                    t.TransactionDate >= fromDate &&
                    t.TransactionDate < toDate)
                .OrderBy(t => t.TransactionDate)
                .ThenBy(t => t.Id)
                .ToListAsync();

            var openingBalance = await GetOpeningBalance(
                account,
                fromDate,
                toDate);

            var totalDeposits = transactions
                .Where(t => IsCreditTransaction(t.TransactionType))
                .Sum(t => t.Amount);

            var totalWithdrawals = transactions
                .Where(t => IsDebitTransaction(t.TransactionType))
                .Sum(t => t.Amount);

            var closingBalance = transactions.Count > 0
                ? transactions[^1].BalanceAfterTransaction
                : openingBalance;

            return new BankStatementDto
            {
                AccountNumber = account.AccountNumber,
                AccountType = account.AccountType,
                FromDate = fromDate,
                ToDate = toDate.AddTicks(-1),
                OpeningBalance = openingBalance,
                ClosingBalance = closingBalance,
                TotalDeposits = totalDeposits,
                TotalWithdrawals = totalWithdrawals,

                Transactions = transactions
                    .Select(t => new StatementTransactionDto
                    {
                        TransactionId = t.Id,
                        TransactionType = t.TransactionType,
                        Amount = t.Amount,
                        BalanceAfterTransaction =
                            t.BalanceAfterTransaction,
                        TransactionDate = t.TransactionDate
                    })
                    .ToList()
            };
        }

        // =========================================================
        // CALCULATE OPENING BALANCE
        // =========================================================
        private async Task<decimal> GetOpeningBalance(
            BankAccount account,
            DateTime fromDate,
            DateTime toDate)
        {
            // The last transaction before the statement gives
            // the exact opening balance.
            var previousTransaction = await _context.BankTransactions
                .AsNoTracking()
                .Where(t =>
                    t.BankAccountId == account.Id &&
                    t.TransactionDate < fromDate)
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.Id)
                .FirstOrDefaultAsync();

            if (previousTransaction != null)
            {
                return previousTransaction.BalanceAfterTransaction;
            }

            // The account did not exist during this statement period.
            if (account.CreatedAt >= toDate)
                return 0m;

            // If there is no previous transaction, infer the balance
            // before the earliest recorded transaction where possible.
            var firstTransaction = await _context.BankTransactions
                .AsNoTracking()
                .Where(t => t.BankAccountId == account.Id)
                .OrderBy(t => t.TransactionDate)
                .ThenBy(t => t.Id)
                .FirstOrDefaultAsync();

            if (firstTransaction != null)
            {
                var effect = GetTransactionEffect(firstTransaction);

                return firstTransaction.BalanceAfterTransaction - effect;
            }

            // No transaction history exists, so the original historical
            // balance cannot be determined from the available records.
            return account.Balance;
        }

        // =========================================================
        // TRANSACTION TYPE HELPERS
        // =========================================================
        private static bool IsCreditTransaction(string transactionType)
        {
            return transactionType == "Deposit"
                || transactionType == "Transfer Credit"
                || transactionType == "Initial Deposit";
        }

        private static bool IsDebitTransaction(string transactionType)
        {
            return transactionType == "Withdrawal"
                || transactionType == "Withdraw"
                || transactionType == "Transfer Debit";
        }

        private static decimal GetTransactionEffect(
            BankTransaction transaction)
        {
            if (IsCreditTransaction(transaction.TransactionType))
                return transaction.Amount;

            if (IsDebitTransaction(transaction.TransactionType))
                return -transaction.Amount;

            // Unknown transaction types cannot be inferred safely.
            return 0m;
        }

        // =========================================================
        // CHEQUE BOOK - CREATE REQUEST
        // =========================================================
        public async Task<ChequeBookRequestDto> RequestChequeBook(
            string accountNumber,
            int numberOfLeaves,
            int userId)
        {
            accountNumber = ValidateAccountNumber(accountNumber);

            if (numberOfLeaves < 10 || numberOfLeaves > 100)
                throw new BadRequestException(
                    "Number of cheque leaves must be between 10 and 100.");

            var account = await GetOwnedAccount(accountNumber, userId);

            EnsureAccountIsActive(account.Status);

            var request = new ChequeBookRequest
            {
                BankAccountId = account.Id,
                NumberOfLeaves = numberOfLeaves,
                Status = "Pending",
                RequestDate = DateTime.UtcNow
            };

            _context.ChequeBookRequests.Add(request);
            await _context.SaveChangesAsync();

            return new ChequeBookRequestDto
            {
                Id = request.Id,
                AccountNumber = account.AccountNumber,
                NumberOfLeaves = request.NumberOfLeaves,
                Status = request.Status,
                RequestDate = request.RequestDate
            };
        }

        // =========================================================
        // CHEQUE BOOK - GET MY REQUESTS
        // =========================================================
        public async Task<List<ChequeBookRequestDto>> GetMyChequeBookRequests(
            int userId)
        {
            return await _context.ChequeBookRequests
                .AsNoTracking()
                .Where(r =>
                    r.BankAccount != null &&
                    r.BankAccount.ApplicationUserId == userId)
                .OrderByDescending(r => r.RequestDate)
                .ThenByDescending(r => r.Id)
                .Select(r => new ChequeBookRequestDto
                {
                    Id = r.Id,
                    AccountNumber = r.BankAccount!.AccountNumber,
                    NumberOfLeaves = r.NumberOfLeaves,
                    Status = r.Status,
                    RequestDate = r.RequestDate
                })
                .ToListAsync();
        }

        // =========================================================
        // ADDRESS CHANGE - CREATE REQUEST
        // =========================================================
        public async Task<AddressChangeRequestDto> RequestAddressChange(
            string accountNumber,
            string newAddress,
            int userId)
        {
            accountNumber = ValidateAccountNumber(accountNumber);

            if (string.IsNullOrWhiteSpace(newAddress))
                throw new BadRequestException("New address is required.");

            newAddress = newAddress.Trim();

            var account = await GetOwnedAccount(accountNumber, userId);

            EnsureAccountIsActive(account.Status);

            var user = await _context.ApplicationUsers
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new NotFoundException("User not found.");

            if (!string.IsNullOrWhiteSpace(user.Address) &&
                string.Equals(
                    user.Address.Trim(),
                    newAddress,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new BadRequestException(
                    "The new address is the same as the current address.");
            }

            var request = new AddressChangeRequest
            {
                BankAccountId = account.Id,
                CurrentAddress = user.Address ?? "Not Available",
                NewAddress = newAddress,
                Status = "Pending",
                RequestDate = DateTime.UtcNow
            };

            _context.AddressChangeRequests.Add(request);
            await _context.SaveChangesAsync();

            return new AddressChangeRequestDto
            {
                Id = request.Id,
                AccountNumber = account.AccountNumber,
                CurrentAddress = request.CurrentAddress,
                NewAddress = request.NewAddress,
                Status = request.Status,
                RequestDate = request.RequestDate
            };
        }

        // =========================================================
        // ADDRESS CHANGE - GET MY REQUESTS
        // =========================================================
        public async Task<List<AddressChangeRequestDto>>
            GetMyAddressChangeRequests(int userId)
        {
            return await _context.AddressChangeRequests
                .AsNoTracking()
                .Where(r =>
                    r.BankAccount != null &&
                    r.BankAccount.ApplicationUserId == userId)
                .OrderByDescending(r => r.RequestDate)
                .ThenByDescending(r => r.Id)
                .Select(r => new AddressChangeRequestDto
                {
                    Id = r.Id,
                    AccountNumber = r.BankAccount!.AccountNumber,
                    CurrentAddress = r.CurrentAddress,
                    NewAddress = r.NewAddress,
                    Status = r.Status,
                    RequestDate = r.RequestDate
                })
                .ToListAsync();
        }

        // =========================================================
        // STOP PAYMENT - CREATE REQUEST
        // =========================================================
        public async Task<StopPaymentRequestDto> RequestStopPayment(
            string accountNumber,
            string chequeNumber,
            string reason,
            int userId)
        {
            accountNumber = ValidateAccountNumber(accountNumber);

            if (string.IsNullOrWhiteSpace(chequeNumber))
                throw new BadRequestException("Cheque number is required.");

            if (string.IsNullOrWhiteSpace(reason))
                throw new BadRequestException("Reason is required.");

            chequeNumber = chequeNumber.Trim();
            reason = reason.Trim();

            var account = await GetOwnedAccount(accountNumber, userId);

            EnsureAccountIsActive(account.Status);

            var existingRequest = await _context.StopPaymentRequests
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.BankAccountId == account.Id &&
                    r.ChequeNumber == chequeNumber &&
                    r.Status == "Pending");

            if (existingRequest != null)
            {
                throw new BadRequestException(
                    "A pending stop payment request already exists " +
                    "for this cheque.");
            }

            var request = new StopPaymentRequest
            {
                BankAccountId = account.Id,
                ChequeNumber = chequeNumber,
                Reason = reason,
                Status = "Pending",
                RequestDate = DateTime.UtcNow
            };

            _context.StopPaymentRequests.Add(request);
            await _context.SaveChangesAsync();

            return new StopPaymentRequestDto
            {
                Id = request.Id,
                AccountNumber = account.AccountNumber,
                ChequeNumber = request.ChequeNumber,
                Reason = request.Reason,
                Status = request.Status,
                RequestDate = request.RequestDate
            };
        }

        // =========================================================
        // STOP PAYMENT - GET MY REQUESTS
        // =========================================================
        public async Task<List<StopPaymentRequestDto>>
            GetMyStopPaymentRequests(int userId)
        {
            return await _context.StopPaymentRequests
                .AsNoTracking()
                .Where(r =>
                    r.BankAccount != null &&
                    r.BankAccount.ApplicationUserId == userId)
                .OrderByDescending(r => r.RequestDate)
                .ThenByDescending(r => r.Id)
                .Select(r => new StopPaymentRequestDto
                {
                    Id = r.Id,
                    AccountNumber = r.BankAccount!.AccountNumber,
                    ChequeNumber = r.ChequeNumber,
                    Reason = r.Reason,
                    Status = r.Status,
                    RequestDate = r.RequestDate
                })
                .ToListAsync();
        }

        // =========================================================
        // ADMIN - APPROVE ADDRESS CHANGE REQUEST
        // =========================================================
        public async Task<object> ApproveAddressChangeRequest(int requestId)
        {
            var request = await _context.AddressChangeRequests
                .Include(r => r.BankAccount)
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null)
                throw new NotFoundException(
                    "Address change request not found.");

            if (request.Status != "Pending")
                throw new BadRequestException(
                    "This address change request has already been processed.");

            if (request.BankAccount == null)
                throw new NotFoundException("Bank account not found.");

            var user = await _context.ApplicationUsers
                .FirstOrDefaultAsync(u =>
                    u.Id == request.BankAccount.ApplicationUserId);

            if (user == null)
                throw new NotFoundException("Customer not found.");

            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                user.Address = request.NewAddress.Trim();
                request.Status = "Approved";

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return new
                {
                    Message = "Address change request approved successfully.",
                    RequestId = request.Id,
                    AccountNumber = request.BankAccount.AccountNumber,
                    NewAddress = user.Address,
                    Status = request.Status
                };
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }

        // =========================================================
        // PRIVATE VALIDATION HELPERS
        // =========================================================
        private static string ValidateAccountNumber(
            string accountNumber,
            string errorMessage = "Account number is required.")
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                throw new BadRequestException(errorMessage);

            return accountNumber.Trim();
        }

        private static void EnsureAccountIsActive(string status)
        {
            if (!string.Equals(
                status,
                "Active",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new BadRequestException(
                    "This bank account is not active.");
            }
        }
        //..............................
        //..............................
        private async Task<BankAccount> GetOwnedAccount(
            string accountNumber,
            int userId)
        {
            var account = await _context.BankAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a =>
                    a.AccountNumber == accountNumber &&
                    a.ApplicationUserId == userId);

            if (account == null)
                throw new NotFoundException("Bank account not found.");

            return account;
        }

        private static void ValidateStatementYear(int year)
        {
            if (year < 2000 || year > DateTime.UtcNow.Year)
                throw new BadRequestException("Invalid year.");
        }
        // =========================================================
        // GET RECEIVER ACCOUNT DETAILS
        // =========================================================
        public async Task<ReceiverAccountDetailsDto> GetReceiverDetails(
            string accountNumber)
        {
            accountNumber = ValidateAccountNumber(accountNumber);

            var account = await _context.BankAccounts
                .AsNoTracking()
                .Include(a => a.ApplicationUser)
                .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);

            if (account == null)
                throw new NotFoundException("Receiver account not found.");

            if (account.ApplicationUser == null)
                throw new NotFoundException("Account holder not found.");

            string maskedNumber =
                new string('*', Math.Max(0, account.AccountNumber.Length - 4))
                + account.AccountNumber[^Math.Min(4, account.AccountNumber.Length)..];

            return new ReceiverAccountDetailsDto
            {
                AccountHolderName = account.ApplicationUser.UserName,
                MaskedAccountNumber = maskedNumber,
                AccountType = account.AccountType,
                Status = account.Status
            };
        }


    }
}