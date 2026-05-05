namespace lab6_data_service.Data.Entities
{
    public class PeriodEntity
    {
        public Guid Id { get; set; }
        public Guid PlantId { get; set; }
        public PlantEntity Plant { get; set; } = null!;

        public string Name { get; set; } = string.Empty;
        public DateTime StartedAt { get; set; }
        public DateTime EndedAt { get; set; }

        public List<MeasurementEntity> Measurements { get; set; } = new();
        public List<BalanceResultEntity> BalanceResults { get; set; } = new();
    }
}
