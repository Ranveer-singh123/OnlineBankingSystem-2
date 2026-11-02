
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineBankingSystem.DTOs.BankAccount;
using OnlineBankingSystem.DTOs.ChequeBookRequest;
using OnlineBankingSystem.DTOs.AddressChangeRequest;
using OnlineBankingSystem.DTOs.StopPaymentRequest;
using OnlineBankingSystem.Services;
using System.Security.Claims;

namespace OnlineBankingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BankAccountController : ControllerBase
    {
        private readonly BankAccountService _accountService;

        public BankAccountController(BankAccountService accountService)
        {
            _accountService = accountService;
        }

        // =========================================================
        // CREATE BANK ACCOUNT
        // POST: api/BankAccount
        // =========================================================
        [HttpPost]
        public async Task<IActionResult> CreateAccount(
            [FromBody] CreateBankAccountDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            var account = await _accountService.CreateAccount(dto, userId);

            return Ok(account);
        }

        // =========================================================
        // GET MY ACCOUNTS
        // GET: api/BankAccount
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> GetMyAccounts()
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            var accounts = await _accountService.GetMyAccounts(userId);

            return Ok(accounts);
        }
       
        // =========================================================
        // GET RECEIVER ACCOUNT DETAILS
        // GET: api/BankAccount/receiver/{accountNumber}
        // =========================================================
        [HttpGet("receiver/{accountNumber}")]
        public async Task<IActionResult> GetReceiverDetails(
            string accountNumber)
                {
                    var receiver = await _accountService.GetReceiverDetails(
                        accountNumber);

                    return Ok(receiver);
                }


        // =========================================================
        // GET BALANCE
        // GET: api/BankAccount/balance/{accountNumber}
        // =========================================================
        [HttpGet("balance/{accountNumber}")]
        public async Task<IActionResult> GetBalance(
            string accountNumber)
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            var balance = await _accountService.GetBalance(
                accountNumber, userId);

            return Ok(balance);
        }

        // =========================================================
        // DEPOSIT MONEY
        // POST: api/BankAccount/{accountNumber}/deposit
        // =========================================================
        [HttpPost("{accountNumber}/deposit")]
        public async Task<IActionResult> Deposit(
            string accountNumber,
            [FromBody] DepositDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            var response = await _accountService.Deposit(
                accountNumber,
                dto.Amount,
                userId);

            return Ok(response);
        }

        // =========================================================
        // WITHDRAW MONEY
        // POST: api/BankAccount/{accountNumber}/withdraw
        // =========================================================
        [HttpPost("{accountNumber}/withdraw")]
        public async Task<IActionResult> Withdraw(
            string accountNumber,
            [FromBody] WithdrawDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            var response = await _accountService.Withdraw(
                accountNumber,
                dto.Amount,
                userId);

            return Ok(response);
        }

        // =========================================================
        // GET TRANSACTION HISTORY
        // GET: api/BankAccount/{accountNumber}/transactions
        // =========================================================
        [HttpGet("{accountNumber}/transactions")]
        public async Task<IActionResult> GetTransactionHistory(
            string accountNumber)
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            var transactions =
                await _accountService.GetTransactionHistory(
                    accountNumber,
                    userId);

            return Ok(transactions);
        }

        // =========================================================
        // TRANSFER MONEY
        // POST: api/BankAccount/transfer
        // =========================================================
        [HttpPost("transfer")]
        public async Task<IActionResult> TransferMoney(
            [FromBody] TransferMoneyDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            await _accountService.TransferMoney(
                dto.FromAccountNumber,
                dto.ToAccountNumber,
                dto.Amount,
                userId);

            return Ok(new
            {
                Message = "Money transferred successfully."
            });
        }

        // =========================================================
        // MONTHLY BANK STATEMENT
        // GET: api/BankAccount/{accountNumber}/statement/monthly
        // Example: ?year=2026&month=10
        // =========================================================
        [HttpGet("{accountNumber}/statement/monthly")]
        public async Task<IActionResult> GetMonthlyStatement(
            string accountNumber,
            [FromQuery] int year,
            [FromQuery] int month)
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            var statement =
                await _accountService.GetMonthlyStatement(
                    accountNumber,
                    year,
                    month,
                    userId);

            return Ok(statement);
        }

        // =========================================================
        // ANNUAL BANK STATEMENT
        // GET: api/BankAccount/{accountNumber}/statement/annual
        // Example: ?year=2026
        // =========================================================
        [HttpGet("{accountNumber}/statement/annual")]
        public async Task<IActionResult> GetAnnualStatement(
            string accountNumber,
            [FromQuery] int year)
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            var statement =
                await _accountService.GetAnnualStatement(
                    accountNumber,
                    userId,
                    year);

            return Ok(statement);
        }

        // =========================================================
        // CHEQUE BOOK - CREATE REQUEST
        // POST: api/BankAccount/{accountNumber}/chequebook-request
        // =========================================================
        [HttpPost("{accountNumber}/chequebook-request")]
        public async Task<IActionResult> RequestChequeBook(
            string accountNumber,
            [FromBody] CreateChequeBookRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            var request = await _accountService.RequestChequeBook(
                accountNumber,
                dto.NumberOfLeaves,
                userId);

            return Ok(request);
        }

        // =========================================================
        // CHEQUE BOOK - GET MY REQUESTS
        // GET: api/BankAccount/chequebook-requests
        // =========================================================
        [HttpGet("chequebook-requests")]
        public async Task<IActionResult> GetMyChequeBookRequests()
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            var requests =
                await _accountService.GetMyChequeBookRequests(userId);

            return Ok(requests);
        }

        // =========================================================
        // ADDRESS CHANGE - CREATE REQUEST
        // POST: api/BankAccount/{accountNumber}/address-change-request
        // =========================================================
        [HttpPost("{accountNumber}/address-change-request")]
        public async Task<IActionResult> RequestAddressChange(
            string accountNumber,
            [FromBody] CreateAddressChangeRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            var request =
                await _accountService.RequestAddressChange(
                    accountNumber,
                    dto.NewAddress,
                    userId);

            return Ok(request);
        }

        // =========================================================
        // ADDRESS CHANGE - GET MY REQUESTS
        // GET: api/BankAccount/address-change-requests
        // =========================================================
        [HttpGet("address-change-requests")]
        public async Task<IActionResult> GetMyAddressChangeRequests()
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            var requests =
                await _accountService.GetMyAddressChangeRequests(userId);

            return Ok(requests);
        }

        // =========================================================
        // ADMIN - APPROVE ADDRESS CHANGE REQUEST
        // POST: api/BankAccount/address-change-requests/{requestId}/approve
        // ADMIN ONLY
        // =========================================================
        [Authorize(Roles = "Admin")]
        [HttpPost("address-change-requests/{requestId:int}/approve")]
        public async Task<IActionResult> ApproveAddressChangeRequest(
            int requestId)
        {
            if (requestId <= 0)
                return BadRequest(new
                {
                    Message = "Invalid request ID."
                });

            var response =
                await _accountService.ApproveAddressChangeRequest(requestId);

            return Ok(response);
        }

        // =========================================================
        // STOP PAYMENT - CREATE REQUEST
        // POST: api/BankAccount/{accountNumber}/stop-payment-request
        // =========================================================
        [HttpPost("{accountNumber}/stop-payment-request")]
        public async Task<IActionResult> RequestStopPayment(
            string accountNumber,
            [FromBody] CreateStopPaymentRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            var request =
                await _accountService.RequestStopPayment(
                    accountNumber,
                    dto.ChequeNumber,
                    dto.Reason,
                    userId);

            return Ok(request);
        }

        // =========================================================
        // STOP PAYMENT - GET MY REQUESTS
        // GET: api/BankAccount/stop-payment-requests
        // =========================================================
        [HttpGet("stop-payment-requests")]
        public async Task<IActionResult> GetMyStopPaymentRequests()
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized();

            var requests =
                await _accountService.GetMyStopPaymentRequests(userId);

            return Ok(requests);
        }

        // =========================================================
        // PRIVATE HELPER - GET CURRENT USER ID FROM JWT
        // =========================================================
        private bool TryGetCurrentUserId(out int userId)
        {
            userId = 0;

            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier);

            return userIdClaim != null
                && int.TryParse(userIdClaim.Value, out userId)
                && userId > 0;
        }
    }
}