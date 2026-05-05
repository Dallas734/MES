using lab6_backend.Models;
using lab6_backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace lab6_backend.Controllers
{
    [ApiController]
    [Route("api/balance")]
    public class BalanceController : ControllerBase
    {
        private readonly IBalanceService _service;

        public BalanceController(IBalanceService service)
        {
            _service = service;
        }

        [HttpPost("solve")]
        public ActionResult<BalanceResponse> Solve([FromBody] BalanceRequest request)
        {
            var result = _service.Solve(request);
            return Ok(result);
        }
    }
}
