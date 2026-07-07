using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using BillingSystemAPI.Models;


namespace BillingSystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BillingController : ControllerBase
    {
        private readonly IConfiguration _config;


        public BillingController(IConfiguration config)
        {
            _config = config;
        }


        // POST api/billing
        // Receives a BillingRecord as JSON and inserts it into the Billing table
        [HttpPost]
        public IActionResult SaveBilling([FromBody] BillingRecord record)
        {
            if (record == null)
                return BadRequest("No billing data received.");


            string connStr = _config.GetConnectionString("BillingDB")!;


            try
            {
                using var conn = new MySqlConnection(connStr);
                conn.Open();


                string sql = @"INSERT INTO Billing
                    (CustomerID, BillingMonth, PreviousReading, PresentReading,
                     Consumption, RatePerCubic, TotalAmount, Status)
                    VALUES
                    (@CustomerID, @BillingMonth, @PreviousReading, @PresentReading,
                     @Consumption, @RatePerCubic, @TotalAmount, @Status);";


                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@CustomerID", record.CustomerID);
                cmd.Parameters.AddWithValue("@BillingMonth", record.BillingMonth);
                cmd.Parameters.AddWithValue("@PreviousReading", record.PreviousReading);
                cmd.Parameters.AddWithValue("@PresentReading", record.PresentReading);
                cmd.Parameters.AddWithValue("@Consumption", record.Consumption);
                cmd.Parameters.AddWithValue("@RatePerCubic", record.RatePerCubic);
                cmd.Parameters.AddWithValue("@TotalAmount", record.TotalAmount);
                cmd.Parameters.AddWithValue("@Status", record.Status);


                int rows = cmd.ExecuteNonQuery();


                if (rows > 0)
                    return Ok(new { message = "Billing record saved successfully." });
                else
                    return StatusCode(500, "Insert failed — no rows affected.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }
        }


        // GET api/billing/unpaid/{customerId}
        // Returns all Unpaid billing records for a specific customer,
        // most recent first. Returns an empty array when the customer has none.
        [HttpGet("unpaid/{customerId}")]
        public IActionResult GetUnpaidBills(int customerId)
        {
            var bills = new List<UnpaidBill>();
            string connStr = _config.GetConnectionString("BillingDB")!;


            try
            {
                using var conn = new MySqlConnection(connStr);
                conn.Open();


                // Only Unpaid records for this customer, newest first.
                // DATE_FORMAT returns a readable string like "Jun 01, 2025".
                string sql = @"SELECT BillingID,
                                      BillingMonth,
                                      Consumption,
                                      RatePerCubic,
                                      TotalAmount,
                                      Status,
                                      DATE_FORMAT(BillingDate, '%b %d, %Y') AS BillingDate
                               FROM   Billing
                               WHERE  CustomerID = @CustomerID
                               AND    Status = 'Unpaid'
                               ORDER  BY BillingDate DESC;";


                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);


                using var reader = cmd.ExecuteReader();


                while (reader.Read())
                {
                    bills.Add(new UnpaidBill
                    {
                        BillingID = reader.GetInt32("BillingID"),
                        BillingMonth = reader.GetString("BillingMonth"),
                        Consumption = reader.GetInt32("Consumption"),
                        RatePerCubic = reader.GetDecimal("RatePerCubic"),
                        TotalAmount = reader.GetDecimal("TotalAmount"),
                        Status = reader.GetString("Status"),
                        BillingDate = reader.GetString("BillingDate")
                    });
                }


                return Ok(bills);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }
        }
    }
}

