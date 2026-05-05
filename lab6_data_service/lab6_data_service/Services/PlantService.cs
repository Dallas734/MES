using lab6_data_service.Data;
using lab6_data_service.Data.Entities;
using lab6_data_service.Dtos;
using Microsoft.EntityFrameworkCore;

namespace lab6_data_service.Services
{
    public class PlantService : IPlantService
    {
        private readonly AppDbContext _db;
        private readonly SolverClient _solverClient;

        public PlantService(AppDbContext db, SolverClient solverClient)
        {
            _db = db;
            _solverClient = solverClient;
        }

        public async Task<PlantModelResponse> GetModelAsync(Guid plantId, CancellationToken ct = default)
        {
            var plant = await _db.Plants
                .Include(p => p.Nodes)
                .Include(p => p.Flows)
                .FirstOrDefaultAsync(p => p.Id == plantId, ct)
                ?? throw new KeyNotFoundException("Plant not found");

            return new PlantModelResponse
            {
                PlantId = plant.Id,
                Name = plant.Name,
                Nodes = plant.Nodes.Select(n => new PlantNodeDto
                {
                    Id = n.Code,
                    Label = n.Label,
                    Type = n.Type,
                    X = n.X,
                    Y = n.Y
                }).ToList(),
                Flows = plant.Flows.Select(f => new PlantFlowDto
                {
                    Id = f.Code,
                    From = f.FromNodeCode,
                    To = f.ToNodeCode,
                    Min = f.Min,
                    Max = f.Max,
                    DefaultTolerance = f.DefaultTolerance
                }).ToList()
            };
        }

        public async Task<List<PeriodDto>> GetPeriodsAsync(Guid plantId, CancellationToken ct = default)
        {
            return await _db.Periods
                .Where(p => p.PlantId == plantId)
                .OrderByDescending(p => p.StartedAt)
                .Select(p => new PeriodDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    StartedAt = p.StartedAt,
                    EndedAt = p.EndedAt
                })
                .ToListAsync(ct);
        }

        public async Task<PeriodDataResponse> GetPeriodDataAsync(Guid plantId, Guid periodId, CancellationToken ct = default)
        {
            var period = await _db.Periods
                .Include(p => p.Measurements)
                .FirstOrDefaultAsync(p => p.Id == periodId && p.PlantId == plantId, ct)
                ?? throw new KeyNotFoundException("Period not found");

            return new PeriodDataResponse
            {
                PeriodId = period.Id,
                Measurements = period.Measurements.Select(m => new FlowMeasurementDto
                {
                    FlowId = m.FlowCode,
                    Value = m.Value,
                    Tolerance = m.Tolerance,
                    Active = m.Active
                }).ToList()
            };
        }

        public async Task<PeriodDataResponse> UpdateMeasurementsAsync(Guid plantId, Guid periodId, UpdateMeasurementsRequest request, CancellationToken ct = default)
        {
            var period = await _db.Periods
                .Include(p => p.Measurements)
                .Include(p => p.Plant.Flows)
                .FirstOrDefaultAsync(p => p.Id == periodId && p.PlantId == plantId, ct)
                ?? throw new KeyNotFoundException("Period not found");

            foreach (var dto in request.Measurements)
            {
                var entity = period.Measurements.FirstOrDefault(m => m.FlowCode == dto.FlowId);
                var flow1 = period.Plant.Flows.FirstOrDefault(f => f.Code == entity?.FlowCode);

                if (entity is null)
                {
                    period.Measurements.Add(new MeasurementEntity
                    {
                        Id = Guid.NewGuid(),
                        PeriodId = period.Id,
                        FlowCode = dto.FlowId,
                        Value = dto.Value,
                        Tolerance = dto.Tolerance,
                        Active = dto.Active,
                    });
                }
                else
                {
                    entity.Value = dto.Value;
                    entity.Tolerance = dto.Tolerance;
                    entity.Active = dto.Active;
                    flow1?.Min = dto.Min;
                    flow1?.Max = dto.Max;
                }
            }

            await _db.SaveChangesAsync(ct);
            return await GetPeriodDataAsync(plantId, periodId, ct);
        }

        public async Task<SolverBalanceResponse> SolveAsync(Guid plantId, Guid periodId, CancellationToken ct = default)
        {
            var plant = await _db.Plants
                .Include(p => p.Nodes)
                .Include(p => p.Flows)
                .FirstOrDefaultAsync(p => p.Id == plantId, ct)
                ?? throw new KeyNotFoundException("Plant not found");

            var period = await _db.Periods
                .Include(p => p.Measurements)
                .FirstOrDefaultAsync(p => p.Id == periodId && p.PlantId == plantId, ct)
                ?? throw new KeyNotFoundException("Period not found");

            var request = new SolverBalanceRequest
            {
                BalanceNodes = plant.Nodes
                    .Where(n => n.Type == "balance")
                    .Select(n => n.Code)
                    .ToList(),
                Flows = plant.Flows.Select(flow =>
                {
                    var m = period.Measurements.FirstOrDefault(x => x.FlowCode == flow.Code);

                    return new SolverFlowDto
                    {
                        Id = flow.Code,
                        From = flow.FromNodeCode,
                        To = flow.ToNodeCode,
                        Value = m?.Value ?? 0,
                        Tolerance = m?.Tolerance ?? flow.DefaultTolerance,
                        Min = flow.Min ?? 0,
                        Max = flow.Max ?? 10000,
                        Active = m?.Active ?? true
                    };
                }).ToList()
            };

            var solverResponse = await _solverClient.SolveAsync(request, ct);

            var oldResults = _db.BalanceResults.Where(r => r.PeriodId == periodId);
            _db.BalanceResults.RemoveRange(oldResults);

            foreach (var flow in solverResponse.BalancedFlows)
            {
                _db.BalanceResults.Add(new BalanceResultEntity
                {
                    Id = Guid.NewGuid(),
                    PeriodId = periodId,
                    FlowCode = flow.Id,
                    BalancedValue = flow.Value,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _db.SaveChangesAsync(ct);
            return solverResponse;
        }

        public async Task<List<PlantListItemDto>> GetPlantsAsync(CancellationToken ct = default)
        {
            return await _db.Plants
                .OrderBy(p => p.Name)
                .Select(p => new PlantListItemDto
                {
                    Id = p.Id,
                    Name = p.Name
                })
                .ToListAsync(ct);
        }
    }
}
