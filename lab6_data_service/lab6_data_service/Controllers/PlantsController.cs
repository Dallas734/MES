using lab6_data_service.Dtos;
using lab6_data_service.Services;
using Microsoft.AspNetCore.Mvc;

namespace lab6_data_service.Controllers
{
    [ApiController]
    [Route("api/plants")]
    public class PlantsController : ControllerBase
    {
        private readonly IPlantService _service;

        public PlantsController(IPlantService service)
        {
            _service = service;
        }

        [HttpGet("{plantId:guid}/model")]
        public async Task<ActionResult<PlantModelResponse>> GetModel(Guid plantId, CancellationToken ct)
        {
            return Ok(await _service.GetModelAsync(plantId, ct));
        }

        [HttpGet("{plantId:guid}/periods")]
        public async Task<ActionResult<List<PeriodDto>>> GetPeriods(Guid plantId, CancellationToken ct)
        {
            return Ok(await _service.GetPeriodsAsync(plantId, ct));
        }

        [HttpGet("{plantId:guid}/periods/{periodId:guid}")]
        public async Task<ActionResult<PeriodDataResponse>> GetPeriod(Guid plantId, Guid periodId, CancellationToken ct)
        {
            return Ok(await _service.GetPeriodDataAsync(plantId, periodId, ct));
        }

        [HttpPut("{plantId:guid}/periods/{periodId:guid}/measurements")]
        public async Task<ActionResult<PeriodDataResponse>> UpdateMeasurements(
            Guid plantId,
            Guid periodId,
            [FromBody] UpdateMeasurementsRequest request,
            CancellationToken ct)
        {
            return Ok(await _service.UpdateMeasurementsAsync(plantId, periodId, request, ct));
        }

        [HttpPost("{plantId:guid}/periods/{periodId:guid}/solve")]
        public async Task<ActionResult<SolverBalanceResponse>> Solve(Guid plantId, Guid periodId, CancellationToken ct)
        {
            return Ok(await _service.SolveAsync(plantId, periodId, ct));
        }

        [HttpGet]
        public async Task<ActionResult<List<PlantListItemDto>>> GetPlants(CancellationToken ct)
        {
            return Ok(await _service.GetPlantsAsync(ct));
        }
    }
}
