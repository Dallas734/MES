using lab6_data_service.Dtos;

namespace lab6_data_service.Services
{
    public interface IPlantService
    {
        Task<PlantModelResponse> GetModelAsync(Guid plantId, CancellationToken ct = default);
        Task<List<PeriodDto>> GetPeriodsAsync(Guid plantId, CancellationToken ct = default);
        Task<PeriodDataResponse> GetPeriodDataAsync(Guid plantId, Guid periodId, CancellationToken ct = default);
        Task<PeriodDataResponse> UpdateMeasurementsAsync(Guid plantId, Guid periodId, UpdateMeasurementsRequest request, CancellationToken ct = default);
        Task<SolverBalanceResponse> SolveAsync(Guid plantId, Guid periodId, CancellationToken ct = default);

        Task<List<PlantListItemDto>> GetPlantsAsync(CancellationToken ct = default);
    }
}
