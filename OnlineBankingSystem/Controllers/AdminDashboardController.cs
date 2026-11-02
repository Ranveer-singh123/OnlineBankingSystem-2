using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBankingSystem.Data;
using System.Net.Http.Headers;
using static System.Net.Mime.MediaTypeNames;

namespace OnlineBankingSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : Controller
    {
        // =====================================================
        // DATABASE CONTEXT
        // Database se data lene ke liye
        // =====================================================
        private readonly BankingDbContext _context;

        // =====================================================
        // CONSTRUCTOR
        // BankingDbContext inject hoga
        // =====================================================
        public AdminDashboardController(BankingDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // ADMIN DASHBOARD
        // =====================================================
        public IActionResult Index()
        {
            return View();
        }

        // =====================================================
        // ADDRESS CHANGE REQUESTS
        // Admin ko customer ki requests dikhayega
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> AddressRequests()
        {
            var requests = await _context.AddressChangeRequests
                .Include(r => r.BankAccount)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return View(requests);
        }

        // =====================================================
        // APPROVE ADDRESS CHANGE REQUEST
        // Admin Dashboard se API ko call karega
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> ApproveAddressRequest(int requestId)
        {
            try
            {
                // ============================================
                // GET JWT TOKEN FROM SESSION
                // ============================================
                var jwtToken = HttpContext.Session.GetString("JwtToken");

                // Login check
                if (string.IsNullOrEmpty(jwtToken))
                {
                    return RedirectToAction("Login", "Account");
                }

                // ============================================
                // CREATE HTTP CLIENT
                // ============================================
                var client = new HttpClient();

                client.BaseAddress = new Uri($"{Request.Scheme}://{Request.Host}");

                // ============================================
                // SEND JWT TOKEN TO API
                // ============================================
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", jwtToken);

                // ============================================
                // CALL APPROVE API
                // ============================================
                var response = await client.PostAsync(
                    $"/api/BankAccount/address-change-requests/{requestId}/approve",null);

                // ============================================
                // SUCCESS
                // ============================================
                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Address change request approved successfully.";

                    return RedirectToAction(nameof(AddressRequests));
                }

                // ============================================
                // API ERROR
                // ============================================
                var error = await response.Content.ReadAsStringAsync();

                TempData["Error"] = "Approval failed: " + error;

                return RedirectToAction(nameof(AddressRequests));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;

                return RedirectToAction(nameof(AddressRequests));
            }
        }

        // =====================================================
        // REJECT ADDRESS CHANGE REQUEST
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> RejectAddressRequest(int requestId)
        {
            var request = await _context.AddressChangeRequests
                .Include(r => r.BankAccount)
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null)
            {
                TempData["Error"] = "Address change request not found.";

                return RedirectToAction(nameof(AddressRequests));
            }

            // Only Pending requests can be rejected
            if (request.Status != "Pending")
            {
                TempData["Error"] ="This request has already been processed.";

                return RedirectToAction(nameof(AddressRequests));
            }

            // Reject request
            request.Status = "Rejected";

            await _context.SaveChangesAsync();

            TempData["Success"] ="Address change request rejected successfully.";

            return RedirectToAction(nameof(AddressRequests));
        }

        // =====================================================
        // STOP PAYMENT REQUESTS
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> StopPaymentRequests()
        {
            var requests = await _context.StopPaymentRequests
                .Include(r => r.BankAccount)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return View(requests);
        }

        // =====================================================
        // APPROVE STOP PAYMENT REQUEST
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> ApproveStopPaymentRequest(
            int requestId)
        {
            var request = await _context.StopPaymentRequests
                .Include(r => r.BankAccount)
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null)
            {
                TempData["Error"] =
                    "Stop payment request not found.";

                return RedirectToAction(
                    nameof(StopPaymentRequests));
            }

            // Only Pending requests can be approved
            if (request.Status != "Pending")
            {
                TempData["Error"] =
                    "This request has already been processed.";

                return RedirectToAction(
                    nameof(StopPaymentRequests));
            }

            request.Status = "Approved";

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Stop payment request approved successfully.";

            return RedirectToAction(
                nameof(StopPaymentRequests));
        }

        // =====================================================
        // REJECT STOP PAYMENT REQUEST
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> RejectStopPaymentRequest(
            int requestId)
        {
            var request = await _context.StopPaymentRequests
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null)
            {
                TempData["Error"] =
                    "Stop payment request not found.";

                return RedirectToAction(
                    nameof(StopPaymentRequests));
            }

            // Only Pending requests can be rejected
            if (request.Status != "Pending")
            {
                TempData["Error"] =
                    "This request has already been processed.";

                return RedirectToAction(
                    nameof(StopPaymentRequests));
            }

            request.Status = "Rejected";

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Stop payment request rejected successfully.";

            return RedirectToAction(
                nameof(StopPaymentRequests));
        }


        // =====================================================
        // CHEQUE BOOK REQUESTS
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> ChequeBookRequests()
        {
            var requests = await _context.ChequeBookRequests
                .Include(r => r.BankAccount)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return View(requests);
        }

        // =====================================================
        // APPROVE CHEQUE BOOK REQUEST
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> ApproveChequeBookRequest(
            int requestId)
        {
            var request = await _context.ChequeBookRequests
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null)
            {
                TempData["Error"] =
                    "Cheque book request not found.";

                return RedirectToAction(
                    nameof(ChequeBookRequests));
            }

            // Only Pending requests can be approved
            if (request.Status != "Pending")
            {
                TempData["Error"] =
                    "This request has already been processed.";

                return RedirectToAction(
                    nameof(ChequeBookRequests));
            }

            request.Status = "Approved";

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Cheque book request approved successfully.";

            return RedirectToAction(
                nameof(ChequeBookRequests));
        }

        // =====================================================
        // REJECT CHEQUE BOOK REQUEST
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> RejectChequeBookRequest(
            int requestId)
        {
            var request = await _context.ChequeBookRequests
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null)
            {
                TempData["Error"] =
                    "Cheque book request not found.";

                return RedirectToAction(
                    nameof(ChequeBookRequests));
            }

            // Only Pending requests can be rejected
            if (request.Status != "Pending")
            {
                TempData["Error"] =
                    "This request has already been processed.";

                return RedirectToAction(
                    nameof(ChequeBookRequests));
            }

            request.Status = "Rejected";

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Cheque book request rejected successfully.";

            return RedirectToAction(
                nameof(ChequeBookRequests));
        }



    }
}
