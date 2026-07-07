namespace BillingSystemAPI.Models
{
    public class LoginResponse
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        // 0 for Biller/Admin accounts (NULL in DB), the linked customer for Customer accounts
        public int CustomerID { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}

