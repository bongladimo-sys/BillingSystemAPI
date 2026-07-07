namespace BillingSystemAPI.Models
{
    // Represents a single Unpaid billing record returned to the mobile app
    // by GET api/billing/unpaid/{customerId}
    public class UnpaidBill
    {
        public int BillingID { get; set; }
        public string BillingMonth { get; set; } = string.Empty;
        public int Consumption { get; set; }
        public decimal RatePerCubic { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;

        // Pre-formatted date string (e.g. "Jun 01, 2025") from DATE_FORMAT in SQL
        public string BillingDate { get; set; } = string.Empty;
    }
}
