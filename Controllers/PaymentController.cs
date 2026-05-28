using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using THM.Middleware.Models;
using Npgsql;

namespace THM.Middleware.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public PaymentController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        [HttpPost("check")]
        public IActionResult CheckPayment([FromBody] Payment_Request request)
        {
            var apiKey = Request.Headers["THM_SecretKey123"].FirstOrDefault();

            var configuredApiKey = _configuration["THM_SecretKey123"];

            if (apiKey != configuredApiKey)
            {
                return Unauthorized(new
                {
                    message = "Invalid API key"
                });
            }

            string connString = _configuration.GetConnectionString("DefaultConnection");

            using var conn = new NpgsqlConnection(connString);

            conn.Open();

            string sql = @"
                SELECT application_fee_paid, deposit_paid
                FROM student_payments
                WHERE student_name = @studentName
            ";

            using var cmd = new NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("studentName", request.student_name);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return Ok(new
                {
                    receivedName = request.student_name,
                    applicationFeePaid = Convert.ToBoolean(reader["application_fee_paid"]),
                    depositPaid = Convert.ToBoolean(reader["deposit_paid"])
                });
            }

            return NotFound(new
            {
                message = "Student not found"
            });
        }
        [HttpGet("bank-details")]
        public IActionResult GetBankDetails()
        {
            var apiKey = Request.Headers["THM_SecretKey123"].FirstOrDefault();

            var configuredApiKey = _configuration["THM_SecretKey123"];

            if (apiKey != configuredApiKey)
            {
                return Unauthorized(new
                {
                    message = "Invalid API key"
                });
            }

            string connString = _configuration.GetConnectionString("DefaultConnection");

            using var conn = new NpgsqlConnection(connString);

            conn.Open();

            string sql = @"
                SELECT bank_name, account_name, account_number
                FROM bank_account";

            using var cmd = new NpgsqlCommand(sql, conn);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return Ok(new
                {
                    bankName = reader["bank_name"].ToString(),
                    accountName = reader["account_name"].ToString(),
                    accountNumber = reader["account_number"].ToString()
                });
            }

            return NotFound(new
            {
                message = "No bank account found"
            });
        }
    }
}

// https://swarm-passivism-tartly.ngrok-free.dev/api/payment/check -- payment check API endpoint
// https://swarm-passivism-tartly.ngrok-free.dev/api/payment/bank-details -- bank details API endpoint