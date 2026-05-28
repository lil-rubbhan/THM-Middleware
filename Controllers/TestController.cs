using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace THM.Middleware.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public TestController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("db-test")]
        public IActionResult TestDatabaseConnection()
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using var connection = new NpgsqlConnection(connectionString);

                connection.Open();

                return Ok("PostgreSQL connection successful!");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database connection failed: {ex.Message}");
            }
        }
    }
}