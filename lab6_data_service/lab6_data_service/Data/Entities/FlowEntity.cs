namespace lab6_data_service.Data.Entities
{
    public class FlowEntity
    {
        public Guid Id { get; set; }
        public Guid PlantId { get; set; }
        public PlantEntity Plant { get; set; } = null!;

        public string Code { get; set; } = string.Empty; // F1, F2...
        public string FromNodeCode { get; set; } = string.Empty;
        public string ToNodeCode { get; set; } = string.Empty;

        public double? Min { get; set; }
        public double? Max { get; set; }
        public double DefaultTolerance { get; set; } = 0.1;
    }
}
