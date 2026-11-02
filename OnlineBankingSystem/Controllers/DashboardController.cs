using Microsoft.AspNetCore.Mvc;
using OnlineBankingSystem.Models;
using OnlineBankingSystem.DTOs.Admin;
using OnlineBankingSystem.DTOs.BankAccount;
using System.Net.Http.Headers;
using System.Text.Json;

namespace OnlineBankingSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DashboardController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }


        // =========================================================
        // CUSTOMER DASHBOARD
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // -----------------------------------------------------
            // SESSION SE USER INFORMATION READ KARNA
            // -----------------------------------------------------

            var userName =
                HttpContext.Session.GetString("UserName");

            var role =
                HttpContext.Session.GetString("Role");

            var jwtToken =
                HttpContext.Session.GetString("JwtToken");


            // -----------------------------------------------------
            // CHECK LOGIN
            // -----------------------------------------------------

            if (string.IsNullOrEmpty(userName) ||
                string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }


            // -----------------------------------------------------
            // USER INFORMATION VIEW KO SEND KARNA
            // -----------------------------------------------------

            ViewBag.UserName = userName;
            ViewBag.Role = role;


            // =====================================================
            // WEB API CALL
            // GET: api/BankAccount
            // =====================================================

            try
            {
                var client =
                    _httpClientFactory.CreateClient();


                // -------------------------------------------------
                // CURRENT APPLICATION KA BASE URL
                // -------------------------------------------------

                client.BaseAddress =
                    new Uri(
                        $"{Request.Scheme}://{Request.Host}"
                    );


                // -------------------------------------------------
                // JWT TOKEN API REQUEST KE SAATH SEND KARNA
                // -------------------------------------------------

                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        jwtToken
                    );


                // -------------------------------------------------
                // CUSTOMER KE ACCOUNTS GET KARNA
                // -------------------------------------------------

                var response =
                    await client.GetAsync(
                        "/api/BankAccount"
                    );


                // -------------------------------------------------
                // AGAR API SUCCESSFUL HAI
                // -------------------------------------------------

                if (response.IsSuccessStatusCode)
                {
                    var json =
                        await response.Content.ReadAsStringAsync();


                    var accounts =
                        JsonSerializer.Deserialize<
                            List<DashboardAccountViewModel>
                        >(
                            json,
                            new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            }
                        );


                    ViewBag.Accounts =
                        accounts
                        ?? new List<DashboardAccountViewModel>();
                }
                else
                {
                    ViewBag.Accounts =
                        new List<DashboardAccountViewModel>();

                    ViewBag.ApiError =
                        "Unable to load bank account information.";
                }
            }
            catch
            {
                ViewBag.Accounts =
                    new List<DashboardAccountViewModel>();

                ViewBag.ApiError =
                    "Unable to connect to banking service.";
            }


            return View();
        }

        // =========================================================
        // ACCOUNT DETAILS
        // Selected account ki complete information show karne ke liye.
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> AccountDetails(
            string accountNumber)
        {
            // -----------------------------------------------------
            // SESSION SE JWT TOKEN LENA
            // -----------------------------------------------------

            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }


            // -----------------------------------------------------
            // ACCOUNT NUMBER CHECK
            // -----------------------------------------------------

            if (string.IsNullOrEmpty(accountNumber))
            {
                return RedirectToAction("Index");
            }


            try
            {
                // -------------------------------------------------
                // HTTP CLIENT CREATE
                // -------------------------------------------------

                var client =
                    _httpClientFactory.CreateClient();


                client.BaseAddress =
                    new Uri(
                        $"{Request.Scheme}://{Request.Host}"
                    );


                // -------------------------------------------------
                // JWT TOKEN API KO SEND KARNA
                // -------------------------------------------------

                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                        "Bearer",
                        jwtToken
                    );


                // -------------------------------------------------
                // CUSTOMER KE ACCOUNTS GET KARNA
                // -------------------------------------------------

                var response =
                    await client.GetAsync(
                        "/api/BankAccount"
                    );


                if (!response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }


                // -------------------------------------------------
                // API RESPONSE READ KARNA
                // -------------------------------------------------

                var json =
                    await response.Content.ReadAsStringAsync();


                var accounts =
                    System.Text.Json.JsonSerializer.Deserialize<
                        List<DashboardAccountViewModel>
                    >(
                        json,
                        new System.Text.Json.JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    );


                // -------------------------------------------------
                // SELECTED ACCOUNT FIND KARNA
                // -------------------------------------------------

                var account =
                    accounts?.FirstOrDefault(
                        a =>
                            a.AccountNumber ==
                            accountNumber
                    );


                // -------------------------------------------------
                // ACCOUNT NA MILE
                // -------------------------------------------------

                if (account == null)
                {
                    return RedirectToAction("Index");
                }


                // -------------------------------------------------
                // ACCOUNT DETAILS VIEW KO SEND KARNA
                // -------------------------------------------------

                return View(account);
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }
        //=========================================================
        //     ..DEPOSIT ACTION
        //=========================================================
        [HttpGet]
        public IActionResult Deposit(string accountNumber)
        {
            if (string.IsNullOrEmpty(
                HttpContext.Session.GetString("JwtToken")))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            ViewBag.AccountNumber = accountNumber;

            return View();
        }

        // DEPOSIT POST METHOD
        [HttpPost]
        public async Task<IActionResult> Deposit(string accountNumber,decimal amount)
        {
            // JWT token Session se lena
            var jwtToken = HttpContext.Session.GetString("JwtToken");

            // Agar login nahi hai
            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            // Amount validation
            if (amount <= 0)
            {
                ViewBag.AccountNumber = accountNumber;
                ViewBag.Error =
                    "Please enter a valid amount.";

                return View();
            }

            try
            {
                // HttpClient create karna
                var client =
                    _httpClientFactory.CreateClient();

                // Current application ka URL
                client.BaseAddress =
                    new Uri(
                        $"{Request.Scheme}://{Request.Host}"
                    );

                // JWT token bhejna
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                        "Bearer",
                        jwtToken
                    );

                // DepositDto object banana
                var depositData = new
                {
                    Amount = amount
                };

                // Object ko JSON mein convert karna
                var json =
                    System.Text.Json.JsonSerializer.Serialize(
                        depositData
                    );

                // JSON content create karna
                var content =
                    new StringContent(
                        json,
                        System.Text.Encoding.UTF8,
                        "application/json"
                    );

                // Deposit API call
                var response =
                    await client.PostAsync(
                        $"/api/BankAccount/{accountNumber}/deposit",
                        content
                    );

                // Successful response
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] =
                        $"Rs. {amount:N2} deposited successfully.";

                    return RedirectToAction(
                        "AccountDetails",
                        new
                        {
                            accountNumber = accountNumber
                        });
                }

                // API error read karna
                var errorMessage =
                    await response.Content.ReadAsStringAsync();

                ViewBag.AccountNumber = accountNumber;

                ViewBag.Error =
                    string.IsNullOrEmpty(errorMessage)
                        ? "Deposit failed."
                        : errorMessage;

                return View();
            }
            catch
            {
                ViewBag.AccountNumber = accountNumber;

                ViewBag.Error =
                    "Something went wrong. Please try again.";

                return View();
            }
        }

        //=========================================================
        //    ..WITHDRAW ACTION
        //=========================================================
        [HttpGet]
        public IActionResult Withdraw(string accountNumber)
        {
            // JWT token check
            if (string.IsNullOrEmpty(
                HttpContext.Session.GetString("JwtToken")))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            // Account number View ko bhejna
            ViewBag.AccountNumber = accountNumber;

            return View();
        }
        //=====================================
        // Withdraw POST method
        //===================================
        [HttpPost]
        public async Task<IActionResult> Withdraw(string accountNumber,decimal amount)
        {
            // JWT token Session se lena
            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            // Agar login nahi hai
            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            // Amount validation
            if (amount <= 0)
            {
                ViewBag.AccountNumber = accountNumber;
                ViewBag.Error =
                    "Please enter a valid amount.";

                return View();
            }

            try
            {
                // HttpClient create karna
                var client =
                    _httpClientFactory.CreateClient();

                // Current application ka URL
                client.BaseAddress =
                    new Uri(
                        $"{Request.Scheme}://{Request.Host}"
                    );

                // JWT token Authorization header mein bhejna
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                        "Bearer",
                        jwtToken
                    );

                // WithdrawDto ke liye JSON object
                var withdrawData = new
                {
                    Amount = amount
                };

                // Object ko JSON mein convert karna
                var json =
                    System.Text.Json.JsonSerializer.Serialize(
                        withdrawData
                    );

                // JSON content create karna
                var content =
                    new StringContent(
                        json,
                        System.Text.Encoding.UTF8,
                        "application/json"
                    );

                // Withdraw API call
                var response =
                    await client.PostAsync(
                        $"/api/BankAccount/{accountNumber}/withdraw",
                        content
                    );

                // Successful withdrawal
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] =
                        $"Rs. {amount:N2} withdrawn successfully.";

                    return RedirectToAction(
                        "AccountDetails",
                        new
                        {
                            accountNumber = accountNumber
                        });
                }

                // API se error message lena
                var errorMessage =
                    await response.Content.ReadAsStringAsync();

                ViewBag.AccountNumber = accountNumber;

                ViewBag.Error =
                    string.IsNullOrEmpty(errorMessage)
                        ? "Withdrawal failed."
                        : errorMessage;

                return View();
            }
            catch
            {
                ViewBag.AccountNumber = accountNumber;

                ViewBag.Error =
                    "Something went wrong. Please try again.";

                return View();
            }
        }

        //=========================================================
        //    ..TRANSACTIONS ACTION
        //=========================================================
        [HttpGet]
        public async Task<IActionResult> Transactions(string accountNumber)
        {
            // JWT token Session se lena
            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            // Agar login nahi hai
            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            // Account number check
            if (string.IsNullOrEmpty(accountNumber))
            {
                return RedirectToAction("Index");
            }

            try
            {
                // HttpClient create karna
                var client =
                    _httpClientFactory.CreateClient();

                // Current application ka URL
                client.BaseAddress =
                    new Uri(
                        $"{Request.Scheme}://{Request.Host}"
                    );

                // JWT token Authorization header mein bhejna
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                        "Bearer",
                        jwtToken
                    );

                // Transaction History API call
                var response =
                    await client.GetAsync(
                        $"/api/BankAccount/{accountNumber}/transactions"
                    );

                // Agar API error de
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.AccountNumber = accountNumber;
                    ViewBag.Error =
                        "Unable to load transaction history.";

                    return View(
                        new List<TransactionViewModel>());
                }

                // API response read karna
                var json =
                    await response.Content.ReadAsStringAsync();

                // JSON ko ViewModel list mein convert karna
                var transactions =
                    System.Text.Json.JsonSerializer.Deserialize<
                        List<TransactionViewModel>
                    >(
                        json,
                        new System.Text.Json.JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    )
                    ?? new List<TransactionViewModel>();

                ViewBag.AccountNumber = accountNumber;

                return View(transactions);
            }
            catch
            {
                ViewBag.AccountNumber = accountNumber;
                ViewBag.Error =
                    "Something went wrong while loading transactions.";

                return View(
                    new List<TransactionViewModel>());
            }
        }
        //=========================================================
        //    ..TRANSFER ACTION
        //=========================================================
        [HttpGet]
        public IActionResult Transfer(string accountNumber)
        {
            // JWT token Session se lena
            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            // Agar login nahi hai
            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            // Account number View ko bhejna
            ViewBag.AccountNumber = accountNumber;

            return View();
        }
        // =========================================================
        // VERIFY RECEIVER BEFORE TRANSFER
        // =========================================================
        [HttpPost]
        public async Task<IActionResult> VerifyReceiver(
            string fromAccountNumber,
            string toAccountNumber,
            decimal amount)
        {
            var jwtToken = HttpContext.Session.GetString("JwtToken");

            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Account");

            ViewBag.AccountNumber = fromAccountNumber;
            ViewBag.ToAccountNumber = toAccountNumber;
            ViewBag.Amount = amount;

            if (string.IsNullOrWhiteSpace(toAccountNumber))
            {
                ViewBag.Error = "Please enter receiver account number.";
                return View("Transfer");
            }

            if (amount <= 0)
            {
                ViewBag.Error = "Please enter a valid transfer amount.";
                return View("Transfer");
            }

            if (fromAccountNumber == toAccountNumber)
            {
                ViewBag.Error = "You cannot transfer money to the same account.";
                return View("Transfer");
            }

            try
            {
                var client = _httpClientFactory.CreateClient();

                client.BaseAddress = new Uri(
                    $"{Request.Scheme}://{Request.Host}");

                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", jwtToken);

                var response = await client.GetAsync(
                    $"/api/BankAccount/receiver/{Uri.EscapeDataString(toAccountNumber)}");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = "Receiver account not found or unavailable.";
                    return View("Transfer");
                }

                var responseBody = await response.Content.ReadAsStringAsync();

                var receiver = JsonSerializer.Deserialize<ReceiverAccountDetailsDto>(
                    responseBody,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (receiver == null)
                {
                    ViewBag.Error = "Unable to verify receiver details.";
                    return View("Transfer");
                }

                ViewBag.Receiver = receiver;

                return View("Transfer");
            }
            catch
            {
                ViewBag.Error = "Unable to verify receiver. Please try again.";
                return View("Transfer");
            }
        }

        //==========================================
        // Transfer POST method
        //==========================================
        [HttpPost]
        public async Task<IActionResult> Transfer(string fromAccountNumber, 
            string toAccountNumber, decimal amount)
        {
            // JWT token Session se lena
            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            // Agar login nahi hai
            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            // Amount validation
            if (amount <= 0)
            {
                ViewBag.AccountNumber = fromAccountNumber;
                ViewBag.Error =
                    "Please enter a valid transfer amount.";

                return View();
            }

            // Same account transfer check
            if (fromAccountNumber == toAccountNumber)
            {
                ViewBag.AccountNumber = fromAccountNumber;
                ViewBag.Error =
                    "You cannot transfer money to the same account.";

                return View();
            }

            try
            {
                // HttpClient create karna
                var client =
                    _httpClientFactory.CreateClient();

                // Current application ka URL
                client.BaseAddress =
                    new Uri(
                        $"{Request.Scheme}://{Request.Host}"
                    );

                // JWT token Authorization header mein bhejna
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                        "Bearer",
                        jwtToken
                    );

                // Transfer request JSON
                var transferData = new
                {
                    FromAccountNumber = fromAccountNumber,
                    ToAccountNumber = toAccountNumber,
                    Amount = amount
                };

                // Object ko JSON mein convert karna
                var json =
                    System.Text.Json.JsonSerializer.Serialize(
                        transferData
                    );

                // JSON content
                var content =
                    new StringContent(
                        json,
                        System.Text.Encoding.UTF8,
                        "application/json"
                    );

                // Transfer API call
                var response =
                    await client.PostAsync(
                        "/api/BankAccount/transfer",
                        content
                    );

                // Successful transfer
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] =
                        $"Rs. {amount:N2} transferred successfully.";

                    return RedirectToAction(
                        "AccountDetails",
                        new
                        {
                            accountNumber = fromAccountNumber
                        });
                }

                // API error
                var errorMessage =
                    await response.Content.ReadAsStringAsync();

                ViewBag.AccountNumber = fromAccountNumber;

                ViewBag.Error =
                    string.IsNullOrEmpty(errorMessage)
                        ? "Transfer failed."
                        : errorMessage;

                return View();
            }
            catch
            {
                ViewBag.AccountNumber = fromAccountNumber;

                ViewBag.Error =
                    "Something went wrong while processing the transfer.";

                return View();
            }
        }
        //=========================================================
        //    ..STATEMENTS ACTION METHOD
        //=========================================================
        [HttpGet]
        public IActionResult Statements(string accountNumber)
        {
            // JWT token Session se lena
            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            // Agar login nahi hai
            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            // Account number View ko bhejna
            ViewBag.AccountNumber = accountNumber;

            return View();
        }

        //============================================
        // MONTHLY STATEMENT.
        //=========================================
        [HttpGet]
        public async Task<IActionResult> MonthlyStatement(
              string accountNumber,int? year,int? month)
        {
            // JWT token Session se lena
            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            // Login check
            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            if (string.IsNullOrEmpty(accountNumber))
            {
                return RedirectToAction("Index");
            }

            // Agar year/month select nahi kiya
            // to current year/month use karenge
            int selectedYear =
                year ?? DateTime.Now.Year;

            int selectedMonth =
                month ?? DateTime.Now.Month;

            try
            {
                // HttpClient
                var client =
                    _httpClientFactory.CreateClient();

                // Current application URL
                client.BaseAddress =
                    new Uri(
                        $"{Request.Scheme}://{Request.Host}"
                    );

                // JWT token
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                        "Bearer",
                        jwtToken
                    );

                // Monthly Statement API
                var response =
                    await client.GetAsync(
                        $"/api/BankAccount/{accountNumber}/statement/monthly" +
                        $"?year={selectedYear}&month={selectedMonth}"
                    );

                // API error
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.AccountNumber = accountNumber;
                    ViewBag.Year = selectedYear;
                    ViewBag.Month = selectedMonth;

                    ViewBag.Error =
                        "Unable to load monthly statement.";

                    return View();
                }

                // JSON response
                var json =
                    await response.Content.ReadAsStringAsync();

                // JSON → ViewModel
                var statement =
                    System.Text.Json.JsonSerializer.Deserialize<
                        BankStatementViewModel
                    >(
                        json,
                        new System.Text.Json.JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    );

                if (statement == null)
                {
                    ViewBag.AccountNumber = accountNumber;
                    ViewBag.Year = selectedYear;
                    ViewBag.Month = selectedMonth;

                    ViewBag.Error =
                        "Statement data could not be loaded.";

                    return View();
                }

                return View(statement);
            }
            catch
            {
                ViewBag.AccountNumber = accountNumber;
                ViewBag.Year = selectedYear;
                ViewBag.Month = selectedMonth;

                ViewBag.Error =
                    "Something went wrong while loading the statement.";

                return View();
            }
        }
        // ============================================
        // ANNUAL STATEMENT
        // ============================================
        [HttpGet]
        public async Task<IActionResult> AnnualStatement(string accountNumber,int? year)
        {
            // --------------------------------------------
            // Check JWT Session
            // --------------------------------------------
            var jwtToken = HttpContext.Session.GetString("JwtToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction("Login", "Account");
            }

            // --------------------------------------------
            // Validate Account Number
            // --------------------------------------------
            if (string.IsNullOrEmpty(accountNumber))
            {
                return RedirectToAction("Index");
            }

            // --------------------------------------------
            // Select Year
            // --------------------------------------------
            int selectedYear =
                year ?? DateTime.Now.Year;

            try
            {
                // --------------------------------------------
                // Create HTTP Client
                // --------------------------------------------
                var client =
                    _httpClientFactory.CreateClient();

                client.BaseAddress =
                    new Uri(
                        $"{Request.Scheme}://{Request.Host}");

                // --------------------------------------------
                // Add JWT Token
                // --------------------------------------------
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers
                        .AuthenticationHeaderValue(
                            "Bearer",
                            jwtToken);

                // --------------------------------------------
                // Call Annual Statement API
                // --------------------------------------------
                var response =
                    await client.GetAsync(
                        $"/api/BankAccount/{accountNumber}" +
                        $"/statement/annual?year={selectedYear}");

                // --------------------------------------------
                // Check API Response
                // --------------------------------------------
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.AccountNumber = accountNumber;
                    ViewBag.Year = selectedYear;

                    ViewBag.Error =
                        "Unable to load annual statement.";

                    return View();
                }

                // --------------------------------------------
                // Read API JSON
                // --------------------------------------------
                var json =
                    await response.Content
                        .ReadAsStringAsync();

                // --------------------------------------------
                // Convert JSON to ViewModel
                // --------------------------------------------
                var statement =
                    System.Text.Json.JsonSerializer
                        .Deserialize<BankStatementViewModel>(
                            json,
                            new System.Text.Json
                                .JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            });

                // --------------------------------------------
                // Check Statement Data
                // --------------------------------------------
                if (statement == null)
                {
                    ViewBag.AccountNumber = accountNumber;
                    ViewBag.Year = selectedYear;

                    ViewBag.Error =
                        "Statement data could not be loaded.";

                    return View();
                }

                // --------------------------------------------
                // Send Statement to View
                // --------------------------------------------
                return View(statement);
            }
            catch
            {
                ViewBag.AccountNumber = accountNumber;
                ViewBag.Year = selectedYear;

                ViewBag.Error =
                    "Something went wrong while loading the statement.";

                return View();
            }
        }
        // ============================================
        // CHEQUE BOOK REQUEST PAGE
        // ============================================
        [HttpGet]
        public IActionResult ChequeBookRequest(string accountNumber)
        {
            // --------------------------------------------
            // Check JWT Session
            // --------------------------------------------
            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            // --------------------------------------------
            // Check Account Number
            // --------------------------------------------
            if (string.IsNullOrEmpty(accountNumber))
            {
                return RedirectToAction("Index");
            }

            // --------------------------------------------
            // Send Account Number to View
            // --------------------------------------------
            ViewBag.AccountNumber = accountNumber;

            return View();
        }
        // ============================================
        // SUBMIT CHEQUE BOOK REQUEST
        // ============================================
        [HttpPost]
        public async Task<IActionResult> SubmitChequeBookRequest(
            string accountNumber, int numberOfLeaves)
        {
            if (numberOfLeaves < 10 || numberOfLeaves > 100)
            {
                TempData["ErrorMessage"] =
                    $"Invalid number of leaves received: {numberOfLeaves}";

                return RedirectToAction(
                    "ChequeBookRequest",
                    new { accountNumber });
            }

            // --------------------------------------------
            // Check JWT Session
            // --------------------------------------------
            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            try
            {
                // --------------------------------------------
                // Create HTTP Client
                // --------------------------------------------
                var client =
                    _httpClientFactory.CreateClient();

                client.BaseAddress =
                    new Uri(
                        $"{Request.Scheme}://{Request.Host}");

                // --------------------------------------------
                // Add JWT Token
                // --------------------------------------------
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers
                        .AuthenticationHeaderValue(
                            "Bearer",
                            jwtToken);

                // --------------------------------------------
                // CREATE JSON REQUEST
                // --------------------------------------------
                var requestData = new
                {
                    NumberOfLeaves = numberOfLeaves
                };

                var json =
                    System.Text.Json.JsonSerializer.Serialize(
                        requestData);

                var content = new StringContent( 
                    json, System.Text.Encoding.UTF8, "application/json");

                // CALL CHEQUE BOOK API
                var response =
                            await client.PostAsync(
                               $"/api/BankAccount/{accountNumber}" +
                                "/chequebook-request", content);

                // --------------------------------------------
                // SUCCESS
                // --------------------------------------------
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] =
                        "Cheque book request submitted successfully.";

                    return RedirectToAction(
                        "AccountDetails",
                        new { accountNumber });
                }

                // --------------------------------------------
                // GET API ERROR DETAILS
                // --------------------------------------------
                var errorBody =
                    await response.Content.ReadAsStringAsync();

                TempData["ErrorMessage"] =
                    $"Request failed. Status: {(int)response.StatusCode}. Error: {errorBody}";

                return RedirectToAction(
                    "ChequeBookRequest",
                    new { accountNumber });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] =
                    "Error: " + ex.Message;

                return RedirectToAction(
                    "ChequeBookRequest",
                    new { accountNumber });
            }
        }
        // ============================================
        // MY CHEQUE BOOK REQUESTS
        // ============================================
        [HttpGet]
        public async Task<IActionResult> ChequeBookRequests()
        {
            // ============================================
            // CHECK LOGIN SESSION
            // ============================================
            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            try
            {
                // ============================================
                // CREATE HTTP CLIENT
                // ============================================
                var client =
                    _httpClientFactory.CreateClient();

                client.BaseAddress =
                    new Uri(
                        $"{Request.Scheme}://{Request.Host}");

                // ============================================
                // ADD JWT TOKEN
                // ============================================
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers
                        .AuthenticationHeaderValue(
                            "Bearer",
                            jwtToken);

                // ============================================
                // CALL CHEQUE BOOK REQUEST API
                // ============================================
                var response =
                    await client.GetAsync(
                        "/api/BankAccount/chequebook-requests");

                // ============================================
                // CHECK API RESPONSE
                // ============================================
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error =
                        "Unable to load cheque book requests.";

                    return View(
                        new List<ChequeBookRequestViewModel>());
                }

                // ============================================
                // READ JSON RESPONSE
                // ============================================
                var json =
                    await response.Content
                        .ReadAsStringAsync();

                // ============================================
                // CONVERT JSON TO VIEW MODEL
                // ============================================
                var requests =
                    System.Text.Json.JsonSerializer
                        .Deserialize<
                            List<ChequeBookRequestViewModel>>(
                            json,
                            new System.Text.Json
                                .JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            });

                return View(
                    requests ??
                    new List<ChequeBookRequestViewModel>());
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    "Error: " + ex.Message;

                return View(
                    new List<ChequeBookRequestViewModel>());
            }
        }
        // =========================================================
        // ADDRESS CHANGE REQUEST PAGE
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> AddressChangeRequest(string accountNumber)
        {
            var jwtToken = HttpContext.Session.GetString("JwtToken");

            // Check login
            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction("Login", "Account");
            }

            // Check account number
            if (string.IsNullOrEmpty(accountNumber))
            {
                return RedirectToAction("Index");
            }

            try
            {
                // ============================================
                // CREATE HTTP CLIENT
                // ============================================
                var client = _httpClientFactory.CreateClient();

                client.BaseAddress =
                    new Uri($"{Request.Scheme}://{Request.Host}");

                // Send JWT token to API
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", jwtToken);

                // ============================================
                // GET MY ADDRESS CHANGE REQUESTS FROM API
                // ============================================
                var response = await client.GetAsync(
                    "/api/BankAccount/address-change-requests");

                if (response.IsSuccessStatusCode)
                {
                    var json =
                        await response.Content.ReadAsStringAsync();

                    var requests =
                        JsonSerializer.Deserialize<
                            List<AddressChangeRequestViewModel>>(
                            json,
                            new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            });

                    ViewBag.AccountNumber = accountNumber;

                    return View(
                        requests ??
                        new List<AddressChangeRequestViewModel>());
                }

                ViewBag.Error =
                    "Unable to load address change requests.";

                ViewBag.AccountNumber = accountNumber;

                return View(
                    new List<AddressChangeRequestViewModel>());
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    "Error loading requests: " + ex.Message;

                ViewBag.AccountNumber = accountNumber;

                return View(
                    new List<AddressChangeRequestViewModel>());
            }
        }
        // ============================================
        // MY ADDRESS CHANGE REQUESTS
        // ============================================
        [HttpGet]
        public async Task<IActionResult> MyAddressRequests()
        {
            var jwtToken = HttpContext.Session.GetString("JwtToken");

            // Check login
            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // ============================================
                // CREATE HTTP CLIENT
                // ============================================
                var client = _httpClientFactory.CreateClient();

                client.BaseAddress =
                    new Uri($"{Request.Scheme}://{Request.Host}");

                // Send JWT token
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", jwtToken);

                // ============================================
                // GET MY ADDRESS CHANGE REQUESTS
                // ============================================
                var response = await client.GetAsync(
                    "/api/BankAccount/address-change-requests");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error =
                        "Unable to load address change requests.";

                    return View(
                        new List<AddressChangeRequestViewModel>());
                }

                var json =
                    await response.Content.ReadAsStringAsync();

                var requests =
                    JsonSerializer.Deserialize<
                        List<AddressChangeRequestViewModel>>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                return View(
                    requests ??
                    new List<AddressChangeRequestViewModel>());
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    "Error loading requests: " + ex.Message;

                return View(
                    new List<AddressChangeRequestViewModel>());
            }
        }

        // ============================================
        // SUBMIT ADDRESS CHANGE REQUEST
        // ============================================
        [HttpPost]
        public async Task<IActionResult> SubmitAddressChangeRequest(
            string accountNumber,
            string newAddress)
        {
            // ============================================
            // CHECK LOGIN SESSION
            // ============================================
            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            // ============================================
            // VALIDATE ADDRESS
            // ============================================
            if (string.IsNullOrWhiteSpace(newAddress))
            {
                TempData["ErrorMessage"] =
                    "Please enter your new address.";

                return RedirectToAction(
                    "AddressChangeRequest",
                    new { accountNumber });
            }

            try
            {
                // ============================================
                // CREATE HTTP CLIENT
                // ============================================
                var client =
                    _httpClientFactory.CreateClient();

                client.BaseAddress =
                    new Uri(
                        $"{Request.Scheme}://{Request.Host}");

                // ============================================
                // ADD JWT TOKEN
                // ============================================
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers
                        .AuthenticationHeaderValue(
                            "Bearer",
                            jwtToken);

                // ============================================
                // CREATE JSON DATA
                // ============================================
                var requestData = new
                {
                    NewAddress = newAddress
                };

                var json =
                    System.Text.Json.JsonSerializer.Serialize(
                        requestData);

                var content =
                    new StringContent(
                        json,
                        System.Text.Encoding.UTF8,
                        "application/json");

                // ============================================
                // CALL ADDRESS CHANGE API
                // ============================================
                var response =
                    await client.PostAsync(
                        $"/api/BankAccount/{accountNumber}" +
                        "/address-change-request",
                        content);

                // ============================================
                // SUCCESS
                // ============================================
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] =
                        "Address change request submitted successfully.";

                    return RedirectToAction(
                        "AccountDetails",
                        new { accountNumber });
                }

                // ============================================
                // API ERROR
                // ============================================
                var errorBody =
                    await response.Content.ReadAsStringAsync();

                TempData["ErrorMessage"] =
                    $"Request failed. Status: {(int)response.StatusCode}. Error: {errorBody}";

                return RedirectToAction(
                    "AddressChangeRequest",
                    new { accountNumber });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] =
                    "Error: " + ex.Message;

                return RedirectToAction(
                    "AddressChangeRequest",
                    new { accountNumber });
            }
        }
      
        // ============================================================
        // STOP PAYMENT REQUEST - GET PAGE
        // ============================================================
        [HttpGet]
        public IActionResult StopPaymentRequest(string accountNumber)
        {
            // Check whether customer is logged in
            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            // Account number required
            if (string.IsNullOrEmpty(accountNumber))
            {
                return RedirectToAction("Index");
            }

            // Send account number to View
            ViewBag.AccountNumber = accountNumber;

            return View();
        }
        // ============================================================
        // STOP PAYMENT REQUEST - POST
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> SubmitStopPaymentRequest(
            string accountNumber,
            string chequeNumber,
            string reason)
        {
            // --------------------------------------------------------
            // Check login session
            // --------------------------------------------------------
            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }


            // --------------------------------------------------------
            // Validate cheque number
            // --------------------------------------------------------
            if (string.IsNullOrWhiteSpace(chequeNumber))
            {
                TempData["ErrorMessage"] =
                    "Please enter the cheque number.";

                return RedirectToAction(
                    "StopPaymentRequest",
                    new { accountNumber });
            }


            // --------------------------------------------------------
            // Validate reason
            // --------------------------------------------------------
            if (string.IsNullOrWhiteSpace(reason))
            {
                TempData["ErrorMessage"] =
                    "Please enter the reason for stop payment.";

                return RedirectToAction(
                    "StopPaymentRequest",
                    new { accountNumber });
            }


            try
            {
                // ----------------------------------------------------
                // Create HTTP client
                // ----------------------------------------------------
                var client =
                    _httpClientFactory.CreateClient();

                client.BaseAddress =
                    new Uri(
                        $"{Request.Scheme}://{Request.Host}");


                // ----------------------------------------------------
                // Add JWT token
                // ----------------------------------------------------
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers
                        .AuthenticationHeaderValue(
                            "Bearer",
                            jwtToken);


                // ----------------------------------------------------
                // Create request body
                // API expects:
                // {
                //     "chequeNumber": "...",
                //     "reason": "..."
                // }
                // ----------------------------------------------------
                var requestData = new
                {
                    ChequeNumber = chequeNumber,
                    Reason = reason
                };


                // ----------------------------------------------------
                // Convert object to JSON
                // ----------------------------------------------------
                var json =
                    System.Text.Json.JsonSerializer.Serialize(
                        requestData);


                // ----------------------------------------------------
                // Create HTTP content
                // ----------------------------------------------------
                var content =
                    new StringContent(
                        json,
                        System.Text.Encoding.UTF8,
                        "application/json");


                // ----------------------------------------------------
                // Call Stop Payment API
                // ----------------------------------------------------
                var response =
                    await client.PostAsync(
                        $"/api/BankAccount/{accountNumber}" +
                        "/stop-payment-request",
                        content);


                // ----------------------------------------------------
                // If request successful
                // ----------------------------------------------------
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] =
                        "Stop payment request submitted successfully.";

                    return RedirectToAction(
                        "AccountDetails",
                        new { accountNumber });
                }


                // ----------------------------------------------------
                // API returned an error
                // ----------------------------------------------------
                var errorBody =
                    await response.Content.ReadAsStringAsync();

                TempData["ErrorMessage"] =
                    $"Request failed. Status: {(int)response.StatusCode}. Error: {errorBody}";

                return RedirectToAction(
                    "StopPaymentRequest",
                    new { accountNumber });
            }
            catch (Exception ex)
            {
                // ----------------------------------------------------
                // Handle unexpected error
                // ----------------------------------------------------
                TempData["ErrorMessage"] =
                    "Error: " + ex.Message;

                return RedirectToAction(
                    "StopPaymentRequest",
                    new { accountNumber });
            }
        }
        // ============================================================
        // MY STOP PAYMENT REQUESTS
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> StopPaymentRequests()
        {
            // --------------------------------------------------------
            // Check login session
            // --------------------------------------------------------
            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }


            try
            {
                // ----------------------------------------------------
                // Create HTTP client
                // ----------------------------------------------------
                var client =
                    _httpClientFactory.CreateClient();

                client.BaseAddress =
                    new Uri(
                        $"{Request.Scheme}://{Request.Host}");


                // ----------------------------------------------------
                // Add JWT token
                // ----------------------------------------------------
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers
                        .AuthenticationHeaderValue(
                            "Bearer",
                            jwtToken);


                // ----------------------------------------------------
                // Call API
                // ----------------------------------------------------
                var response =
                    await client.GetAsync(
                        "/api/BankAccount/stop-payment-requests");


                // ----------------------------------------------------
                // Check API response
                // ----------------------------------------------------
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error =
                        "Unable to load stop payment requests.";

                    return View(
                        new List<StopPaymentRequestViewModel>());
                }


                // ----------------------------------------------------
                // Read JSON response
                // ----------------------------------------------------
                var json =
                    await response.Content
                        .ReadAsStringAsync();


                // ----------------------------------------------------
                // Convert JSON to ViewModel list
                // ----------------------------------------------------
                var requests =
                    System.Text.Json.JsonSerializer
                        .Deserialize<
                            List<StopPaymentRequestViewModel>>(
                            json,
                            new System.Text.Json
                                .JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            });


                return View(
                    requests ??
                    new List<StopPaymentRequestViewModel>());
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    "Error: " + ex.Message;

                return View(
                    new List<StopPaymentRequestViewModel>());
            }
        }
        // ============================================================
        // ADMIN DASHBOARD
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> AdminDashboard()
        {
            // --------------------------------------------------------
            // Get JWT token from session
            // --------------------------------------------------------
            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            // --------------------------------------------------------
            // Check whether logged-in user is Admin
            // --------------------------------------------------------
            var role =
                HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return RedirectToAction("Index");
            }

            try
            {
                // ----------------------------------------------------
                // Create HTTP client
                // ----------------------------------------------------
                var client =
                    _httpClientFactory.CreateClient();

                client.BaseAddress =
                    new Uri(
                        $"{Request.Scheme}://{Request.Host}");

                // ----------------------------------------------------
                // Add JWT token
                // ----------------------------------------------------
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers
                        .AuthenticationHeaderValue(
                            "Bearer",
                            jwtToken);

                // ----------------------------------------------------
                // Call Admin API
                // ----------------------------------------------------
                var response =
                    await client.GetAsync(
                        "/api/Admin/dashboard");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error =
                        "Unable to load admin dashboard.";

                    return View();
                }

                // ----------------------------------------------------
                // Read API response
                // ----------------------------------------------------
                var json =
                    await response.Content
                        .ReadAsStringAsync();

                var dashboardData = JsonSerializer.Deserialize<AdminDashboardSummaryDto>
                    (
                       json,new JsonSerializerOptions
                       { PropertyNameCaseInsensitive = true }
                     );

                ViewBag.DashboardData = dashboardData;

                return View();
            }
            catch
            {
                ViewBag.Error =
                    "Something went wrong while loading admin dashboard.";

                return View();
            }
        }
        // ============================================================
        // ADMIN REQUESTS
        // Loads all three types of customer requests
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> AdminRequests()
        {
            // --------------------------------------------------------
            // Check JWT session
            // --------------------------------------------------------
            var jwtToken =
                HttpContext.Session.GetString("JwtToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }


            // --------------------------------------------------------
            // Check Admin role
            // --------------------------------------------------------
            var role =
                HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return RedirectToAction("Index");
            }


            try
            {
                // ----------------------------------------------------
                // Create HTTP client
                // ----------------------------------------------------
                var client =
                    _httpClientFactory.CreateClient();

                client.BaseAddress =
                    new Uri(
                        $"{Request.Scheme}://{Request.Host}");


                // ----------------------------------------------------
                // Add JWT token
                // ----------------------------------------------------
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers
                        .AuthenticationHeaderValue(
                            "Bearer",
                            jwtToken);


                // ====================================================
                // 1. CHEQUE BOOK REQUESTS
                // ====================================================
                var chequeResponse =
                    await client.GetAsync(
                        "/api/Admin/chequebook-requests");

                List<AdminChequeBookRequestViewModel>
                    chequeRequests =
                        new();

                if (chequeResponse.IsSuccessStatusCode)
                {
                    var chequeJson =
                        await chequeResponse.Content
                            .ReadAsStringAsync();

                    chequeRequests =
                        System.Text.Json.JsonSerializer
                            .Deserialize<
                                List<AdminChequeBookRequestViewModel>>(
                                    chequeJson,
                                    new System.Text.Json
                                        .JsonSerializerOptions
                                    {
                                        PropertyNameCaseInsensitive = true
                                    })
                        ?? new List<
                            AdminChequeBookRequestViewModel>();
                }


                // ====================================================
                // 2. ADDRESS CHANGE REQUESTS
                // ====================================================
                var addressResponse =
                    await client.GetAsync(
                        "/api/Admin/address-change-requests");

                List<AdminAddressChangeRequestViewModel>
                    addressRequests =
                        new();

                if (addressResponse.IsSuccessStatusCode)
                {
                    var addressJson =
                        await addressResponse.Content
                            .ReadAsStringAsync();

                    addressRequests =
                        System.Text.Json.JsonSerializer
                            .Deserialize<
                                List<AdminAddressChangeRequestViewModel>>(
                                    addressJson,
                                    new System.Text.Json
                                        .JsonSerializerOptions
                                    {
                                        PropertyNameCaseInsensitive = true
                                    })
                        ?? new List<
                            AdminAddressChangeRequestViewModel>();
                }


                // ====================================================
                // 3. STOP PAYMENT REQUESTS
                // ====================================================
                var stopPaymentResponse =
                    await client.GetAsync(
                        "/api/Admin/stop-payment-requests");

                List<AdminStopPaymentRequestViewModel>
                    stopPaymentRequests =
                        new();

                if (stopPaymentResponse.IsSuccessStatusCode)
                {
                    var stopPaymentJson =
                        await stopPaymentResponse.Content
                            .ReadAsStringAsync();

                    stopPaymentRequests =
                        System.Text.Json.JsonSerializer
                            .Deserialize<
                                List<AdminStopPaymentRequestViewModel>>(
                                    stopPaymentJson,
                                    new System.Text.Json
                                        .JsonSerializerOptions
                                    {
                                        PropertyNameCaseInsensitive = true
                                    })
                        ?? new List<
                            AdminStopPaymentRequestViewModel>();
                }


                // ----------------------------------------------------
                // Send all three lists to View
                // ----------------------------------------------------
                ViewBag.ChequeRequests =
                    chequeRequests;

                ViewBag.AddressRequests =
                    addressRequests;

                ViewBag.StopPaymentRequests =
                    stopPaymentRequests;


                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    "Error loading admin requests: "
                    + ex.Message;

                return View();
            }
        }

        // ============================================================
        // ADMIN CUSTOMERS
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> AdminCustomers()
        {
            var jwtToken = HttpContext.Session.GetString("JwtToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction("Login", "Account");
            }

            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return RedirectToAction("Index");
            }

            try
            {
                var client = _httpClientFactory.CreateClient();

                client.BaseAddress =
                    new Uri($"{Request.Scheme}://{Request.Host}");

                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", jwtToken);

                var response =
                    await client.GetAsync("/api/Admin/customers");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error =
                        "Unable to load customers.";

                    return View(new List<AdminCustomerViewModel>());
                }

                var json =
                    await response.Content.ReadAsStringAsync();

                var customers =
                    JsonSerializer.Deserialize<List<AdminCustomerViewModel>>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        })
                    ?? new List<AdminCustomerViewModel>();

                return View(customers);
            }
            catch
            {
                ViewBag.Error =
                    "Something went wrong while loading customers.";

                return View(new List<AdminCustomerViewModel>());
            }
        }
        //===========================================================
        // ADMIN BANK ACCOUNTS
        // Admin bank accounts page with search, filter and sorting
        //===========================================================
        [HttpGet]
        public async Task<IActionResult> AdminBankAccounts(
            string? search,
            string? status,
            string? sortBy)
        {
            var jwtToken = HttpContext.Session.GetString("JwtToken");

            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Account");

            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
                return RedirectToAction("Index");

            // Search/filter values view mein preserve karna
            ViewBag.Search = search ?? "";
            ViewBag.Status = status ?? "All";
            ViewBag.SortBy = sortBy ?? "id";

            try
            {
                var client = _httpClientFactory.CreateClient();

                client.BaseAddress =
                    new Uri($"{Request.Scheme}://{Request.Host}");

                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                        "Bearer", jwtToken);

                var queryString =
                    $"?search={Uri.EscapeDataString(search ?? "")}" +
                    $"&status={Uri.EscapeDataString(status ?? "All")}" +
                    $"&sortBy={Uri.EscapeDataString(sortBy ?? "id")}";

                var response = await client.GetAsync(
                    "/api/Admin/accounts" + queryString);

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = "Unable to load bank accounts.";
                    return View(new List<AdminBankAccountViewModel>());
                }

                var json = await response.Content.ReadAsStringAsync();

                var accounts =
                    JsonSerializer.Deserialize<List<AdminBankAccountViewModel>>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        })
                    ?? new List<AdminBankAccountViewModel>();

                return View(accounts);
            }
            catch
            {
                ViewBag.Error =
                    "Something went wrong while loading bank accounts.";

                return View(new List<AdminBankAccountViewModel>());
            }
        }




    }


    // =============================================================
    // DASHBOARD ACCOUNT VIEW MODEL
    // API se account ki information receive karne ke liye.
    // =============================================================

    public class DashboardAccountViewModel
    {
        public string AccountNumber { get; set; }
            = string.Empty;

        public string AccountType { get; set; }
            = string.Empty;

        public decimal Balance { get; set; }

        public string Status { get; set; }
            = string.Empty;
    }

    public class TransactionViewModel
    {
        public int Id { get; set; }

        public string TransactionType { get; set; }
            = string.Empty;

        public decimal Amount { get; set; }

        public decimal BalanceAfterTransaction { get; set; }

        public DateTime TransactionDate { get; set; }
    }

    public class BankStatementViewModel
    {
        public string AccountNumber { get; set; }
            = string.Empty;

        public string AccountType { get; set; }
            = string.Empty;

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public decimal OpeningBalance { get; set; }

        public decimal ClosingBalance { get; set; }

        public decimal TotalDeposits { get; set; }

        public decimal TotalWithdrawals { get; set; }

        public List<StatementTransactionViewModel>
            Transactions
        { get; set; }
            = new List<StatementTransactionViewModel>();
    }

    public class StatementTransactionViewModel
    {
        public int TransactionId { get; set; }

        public string TransactionType { get; set; }
            = string.Empty;

        public decimal Amount { get; set; }

        public decimal BalanceAfterTransaction { get; set; }

        public DateTime TransactionDate { get; set; }
    }

    public class ChequeBookRequestViewModel
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; } = string.Empty;

        public int NumberOfLeaves { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime RequestDate { get; set; }
    }

    // ============================================
    // ADDRESS CHANGE REQUEST VIEW MODEL
    // ============================================
    public class AddressChangeRequestViewModel
    {
        // Request ID
        public int Id { get; set; }

        // Bank Account Number
        public string AccountNumber { get; set; }
            = string.Empty;

        // Previous / Current Address
        public string CurrentAddress { get; set; }
            = string.Empty;

        // Requested New Address
        public string NewAddress { get; set; }
            = string.Empty;

        // Request Status
        public string Status { get; set; }
            = string.Empty;

        // Request Date
        public DateTime RequestDate { get; set; }
    }

    // ============================================================
    // STOP PAYMENT REQUEST VIEW MODEL
    // ============================================================
    public class StopPaymentRequestViewModel
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; }
            = string.Empty;

        public string ChequeNumber { get; set; }
            = string.Empty;

        public string Reason { get; set; }
            = string.Empty;

        public string Status { get; set; }
            = string.Empty;

        public DateTime RequestDate { get; set; }
    }
    // ============================================================
    // ADMIN CHEQUE BOOK REQUEST VIEW MODEL
    // ============================================================
    public class AdminChequeBookRequestViewModel
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; }
            = string.Empty;

        public int NumberOfLeaves { get; set; }

        public string Status { get; set; }
            = string.Empty;

        public DateTime RequestDate { get; set; }
    }


    // ============================================================
    // ADMIN ADDRESS CHANGE REQUEST VIEW MODEL
    // ============================================================
    public class AdminAddressChangeRequestViewModel
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; }
            = string.Empty;

        public string CurrentAddress { get; set; }
            = string.Empty;

        public string NewAddress { get; set; }
            = string.Empty;

        public string Status { get; set; }
            = string.Empty;

        public DateTime RequestDate { get; set; }
    }


    // ============================================================
    // ADMIN STOP PAYMENT REQUEST VIEW MODEL
    // ============================================================
    public class AdminStopPaymentRequestViewModel
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; }
            = string.Empty;

        public string ChequeNumber { get; set; }
            = string.Empty;

        public string Reason { get; set; }
            = string.Empty;

        public string Status { get; set; }
            = string.Empty;

        public DateTime RequestDate { get; set; }
    }
   
    // ADMIN CUSTOMER VIEW MODEL
    public class AdminCustomerViewModel
    {
        public int Id { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string Role { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }


}
