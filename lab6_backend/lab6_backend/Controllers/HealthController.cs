using Microsoft.AspNetCore.Mvc;

namespace lab6_backend.Controllers
{
    [ApiController]
    [Route("api/health")]
    public class HealthController : Controller
    {
        public HealthController() { }

        [HttpGet("live")]
        public IActionResult Live()
        {
            try
            {
                int result = 10 * 10;

                if (result != 100)
                    throw new Exception("Computation failed");

                return Ok(new { status = "ok" });
            }
            catch
            {
                return StatusCode(500, new { status = "unhealthy" });
            }
        }

        [HttpGet("ready")]
        public IActionResult Ready()
        {
            try
            {
                // 1. Проверка памяти
                var memory = GC.GetTotalMemory(false);

                // 2. Простая логика (можно заменить на проверку БД)
                int result = 5 + 5;

                if (result != 10 || memory <= 0)
                    throw new Exception("Service not ready");

                return Ok(new { status = "ok" });
            }
            catch
            {
                return StatusCode(500, new { status = "not_ready" });
            }
        }
    }
}
