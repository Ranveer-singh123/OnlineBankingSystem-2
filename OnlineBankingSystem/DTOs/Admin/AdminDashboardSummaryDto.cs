namespace OnlineBankingSystem.DTOs.Admin
{
    public class AdminDashboardSummaryDto
    {
        public int TotalCustomers { get; set; }

        public int TotalAccounts { get; set; }

        public decimal TotalBankBalance { get; set; }

        public int PendingChequeBookRequests { get; set; }

        public int PendingAddressChangeRequests { get; set; }

        public int PendingStopPaymentRequests { get; set; }

        public int TotalPendingRequests { get; set; }
    }

}
