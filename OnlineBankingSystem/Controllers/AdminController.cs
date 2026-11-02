using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBankingSystem.Models;
using OnlineBankingSystem.Data;
using OnlineBankingSystem.DTOs.Admin;

namespace OnlineBankingSystem.Controllers
{
    // =========================================================
    // ADMIN CONTROLLER
    // Only Admin users can access this controller.
    // =========================================================
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        // =====================================================
        // ADMIN DASHBOARD
        // GET: api/Admin/dashboard
        // =====================================================
        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard(
            [FromServices] BankingDbContext context)
        {
            var totalCustomers = await context.ApplicationUsers
                .CountAsync(u => u.Role == "Customer");

            var totalAccounts = await context.BankAccounts
                .CountAsync();

            var totalBankBalance = await context.BankAccounts
                .SumAsync(a => a.Balance);

            var pendingChequeBookRequests =
                await context.ChequeBookRequests
                    .CountAsync(r => r.Status == "Pending");

            var pendingAddressChangeRequests =
                await context.AddressChangeRequests
                    .CountAsync(r => r.Status == "Pending");

            var pendingStopPaymentRequests =
                await context.StopPaymentRequests
                    .CountAsync(r => r.Status == "Pending");

            var totalPendingRequests =
                pendingChequeBookRequests +
                pendingAddressChangeRequests +
                pendingStopPaymentRequests;

            var dashboard = new AdminDashboardSummaryDto
            {
                TotalCustomers = totalCustomers,
                TotalAccounts = totalAccounts,
                TotalBankBalance = totalBankBalance,
                PendingChequeBookRequests = pendingChequeBookRequests,
                PendingAddressChangeRequests = pendingAddressChangeRequests,
                PendingStopPaymentRequests = pendingStopPaymentRequests,
                TotalPendingRequests = totalPendingRequests
            };

            return Ok(dashboard);
        }

        // =====================================================
        // GET ALL CUSTOMERS
        // GET: api/Admin/customers
        // =====================================================
        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers(
            [FromServices] BankingDbContext context)
        {
            var customers = await context.ApplicationUsers
                .Where(u => u.Role == "Customer")
                .OrderByDescending(u => u.CreatedAt)
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.Address,
                    u.Role,
                    u.IsActive,
                    u.CreatedAt
                })
                .ToListAsync();

            return Ok(customers);
        }

        // GET: api/Admin/accounts
        // Search, filter aur sorting ke saath bank accounts load karna

        [HttpGet("accounts")]
        public async Task<IActionResult> GetBankAccounts(
            [FromServices] BankingDbContext context,
            [FromQuery] string? search,
            [FromQuery] string? status,
            [FromQuery] string? sortBy)
        {
            var query = context.BankAccounts
                .Include(a => a.ApplicationUser)
                .AsQueryable();

            // 1. Account number ya customer name se search
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(a =>
                    a.AccountNumber.Contains(search) ||
                    (a.ApplicationUser != null &&
                     a.ApplicationUser.UserName.Contains(search)));
            }

            // 2. Active ya Inactive accounts filter
            if (!string.IsNullOrWhiteSpace(status) && status != "All")
            {
                query = query.Where(a => a.Status == status);
            }

            // 3. Sorting
            if (sortBy == "balance")
            {
                query = query.OrderByDescending(a => a.Balance);
            }
            else if (sortBy == "id")
            {
                query = query.OrderByDescending(a => a.Id);
            }
            else
            {
                query = query.OrderByDescending(a => a.Id);
            }

            // 4. Required data return karna
            var accounts = await query
                .Select(a => new
                {
                    a.Id,
                    a.AccountNumber,
                    a.AccountType,
                    a.Balance,
                    a.ApplicationUserId, CustomerName =
                    a.ApplicationUser != null? 
                    a.ApplicationUser.UserName: "Unknown",
                    a.Status
                })
                .ToListAsync();

            return Ok(accounts);
        }

        // =====================================================
        // GET ALL CHEQUE BOOK REQUESTS
        // GET: api/Admin/chequebook-requests
        // =====================================================
        [HttpGet("chequebook-requests")]
        public async Task<IActionResult> GetChequeBookRequests(
            [FromServices] BankingDbContext context)
        {
            // ================================================
            // GET ALL CHEQUE BOOK REQUESTS
            // ================================================
            var requests = await context.ChequeBookRequests
                .Include(r => r.BankAccount)
                .OrderByDescending(r => r.RequestDate)
                .Select(r => new
                {
                    r.Id,AccountNumber = 
                    r.BankAccount!.AccountNumber,
                    r.NumberOfLeaves,
                    r.Status,
                    r.RequestDate
                })
                .ToListAsync();

            return Ok(requests);
        }


        // =====================================================
        // APPROVE CHEQUE BOOK REQUEST
        // PUT: api/Admin/chequebook-requests/{id}/approve
        // =====================================================
        [HttpPut("chequebook-requests/{id}/approve")]
        public async Task<IActionResult> ApproveChequeBookRequest(
            int id, [FromServices] BankingDbContext context)
        {
            // ================================================
            // FIND REQUEST
            // ================================================
            var request = await context.ChequeBookRequests
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
            {
                return NotFound(new
                {
                    Message = "Cheque book request not found."
                });
            }

            // ================================================
            // ONLY PENDING REQUEST CAN BE APPROVED
            // ================================================
            if (request.Status != "Pending")
            {
                return BadRequest(new
                {
                    Message = "Only pending requests can be approved."
                });
            }

            // ================================================
            // APPROVE REQUEST
            // ================================================
            request.Status = "Approved";

            await context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Cheque book request approved successfully.",
                RequestId = request.Id, Status = request.Status
            });
        }

        // =====================================================
        // REJECT CHEQUE BOOK REQUEST
        // PUT: api/Admin/chequebook-requests/{id}/reject
        // =====================================================
        [HttpPut("chequebook-requests/{id}/reject")]
        public async Task<IActionResult> RejectChequeBookRequest(
            int id,
            [FromServices] BankingDbContext context)
        {
            // ================================================
            // FIND REQUEST
            // ================================================
            var request = await context.ChequeBookRequests
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
            {
                return NotFound(new
                {
                    Message = "Cheque book request not found."
                });
            }

            // ================================================
            // ONLY PENDING REQUEST CAN BE REJECTED
            // ================================================
            if (request.Status != "Pending")
            {
                return BadRequest(new
                {
                    Message = "Only pending requests can be rejected."
                });
            }

            // ================================================
            // REJECT REQUEST
            // ================================================
            request.Status = "Rejected";

            await context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Cheque book request rejected successfully.",
                RequestId = request.Id,
                Status = request.Status
            });
        }
        // =====================================================
        // GET ALL ADDRESS CHANGE REQUESTS
        // ADMIN ONLY
        // GET: api/Admin/address-change-requests
        // =====================================================
        [HttpGet("address-change-requests")]
        public async Task<IActionResult> GetAddressChangeRequests(
            [FromServices] BankingDbContext context)
        {
            var requests = await context.AddressChangeRequests
                .Include(r => r.BankAccount)
                .OrderByDescending(r => r.RequestDate)
                .Select(r => new
                {
                    r.Id,
                    AccountNumber = r.BankAccount!.AccountNumber,
                    r.CurrentAddress,
                    r.NewAddress,
                    r.Status,
                    r.RequestDate
                })
                .ToListAsync();

            return Ok(requests);
        }
        // =====================================================
        // APPROVE ADDRESS CHANGE REQUEST
        // ADMIN ONLY
        // PUT: api/Admin/address-change-requests/{id}/approve
        // =====================================================
        [HttpPut("address-change-requests/{id}/approve")]
        public async Task<IActionResult> ApproveAddressChangeRequest(
            int id,
            [FromServices] BankingDbContext context)
        {
            // ============================================
            // FIND REQUEST + ACCOUNT
            // ============================================
            var request = await context.AddressChangeRequests
                .Include(r => r.BankAccount)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
            {
                return NotFound(new
                {
                    Message = "Address change request not found."
                });
            }

            // ============================================
            // ONLY PENDING REQUEST CAN BE APPROVED
            // ============================================
            if (request.Status != "Pending")
            {
                return BadRequest(new
                {
                    Message = "Only pending requests can be approved."
                });
            }

            // ============================================
            // FIND USER
            // ============================================
            if (request.BankAccount == null)
            {
                return NotFound(new
                {
                    Message = "Bank account not found."
                });
            }

            var user = await context.ApplicationUsers
                .FirstOrDefaultAsync(u =>
                    u.Id == request.BankAccount.ApplicationUserId);

            if (user == null)
            {
                return NotFound(new
                {
                    Message = "User not found."
                });
            }

            // ============================================
            // UPDATE ACTUAL USER ADDRESS
            // ============================================
            user.Address = request.NewAddress;

            // ============================================
            // APPROVE REQUEST
            // ============================================
            request.Status = "Approved";

            await context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Address change request approved successfully.",
                RequestId = request.Id,
                AccountNumber = request.BankAccount.AccountNumber,
                NewAddress = user.Address,
                Status = request.Status
            });
        }
        // =====================================================
        // REJECT ADDRESS CHANGE REQUEST
        // ADMIN ONLY
        // PUT: api/Admin/address-change-requests/{id}/reject
        // =====================================================
        [HttpPut("address-change-requests/{id}/reject")]
        public async Task<IActionResult> RejectAddressChangeRequest(
            int id,[FromServices] BankingDbContext context)
        {
            // ============================================
            // FIND REQUEST
            // ============================================
            var request = await context.AddressChangeRequests
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
            {
                return NotFound(new
                {
                    Message = "Address change request not found."
                });
            }

            // ============================================
            // ONLY PENDING REQUEST CAN BE REJECTED
            // ============================================
            if (request.Status != "Pending")
            {
                return BadRequest(new
                {
                    Message = "Only pending requests can be rejected."
                });
            }

            // ============================================
            // REJECT REQUEST
            // ============================================
            request.Status = "Rejected";

            await context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Address change request rejected successfully.",
                RequestId = request.Id,
                Status = request.Status
            });
        }

        //..Admin ko saari customers ki stop-payment requests dikhayega.
        [HttpGet("stop-payment-requests")]
        public async Task<IActionResult> GetStopPaymentRequests(
          [FromServices] BankingDbContext context)
        {
            var requests = await context.StopPaymentRequests
                .Include(r => r.BankAccount)
                .OrderByDescending(r => r.RequestDate)
                .Select(r => new
                {
                    r.Id,
                    AccountNumber = r.BankAccount!.AccountNumber,
                    r.ChequeNumber,
                    r.Reason,
                    r.Status,
                    r.RequestDate
                })
                .ToListAsync();

            return Ok(requests);
        }

        //..Admin — Approve Request....
        [HttpPut("stop-payment-requests/{id}/approve")]
        public async Task<IActionResult> ApproveStopPaymentRequest(
            int id,[FromServices] BankingDbContext context)
        {
            var request = await context.StopPaymentRequests
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
            {
                return NotFound(new
                {
                    Message = "Stop payment request not found."
                });
            }

            if (request.Status != "Pending")
            {
                return BadRequest(new
                {
                    Message = "Only pending requests can be approved."
                });
            }

            request.Status = "Approved";

            await context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Stop payment request approved successfully.",
                RequestId = request.Id,
                ChequeNumber = request.ChequeNumber,
                Status = request.Status
            });
        }

        //...Admin — Reject Request..
        [HttpPut("stop-payment-requests/{id}/reject")]
        public async Task<IActionResult> RejectStopPaymentRequest(
          int id,[FromServices] BankingDbContext context)
        {
            var request = await context.StopPaymentRequests
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
            {
                return NotFound(new
                {
                    Message = "Stop payment request not found."
                });
            }

            if (request.Status != "Pending")
            {
                return BadRequest(new
                {
                    Message = "Only pending requests can be rejected."
                });
            }

            request.Status = "Rejected";

            await context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Stop payment request rejected successfully.",
                RequestId = request.Id,
                ChequeNumber = request.ChequeNumber,
                Status = request.Status
            });
        }

    }
}