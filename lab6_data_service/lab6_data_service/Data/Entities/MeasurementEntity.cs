namespace lab6_data_service.Data.Entities
{
    public class MeasurementEntity
    {
        public Guid Id { get; set; }
        public Guid PeriodId { get; set; }
        public PeriodEntity Period { get; set; } = null!;

        public string FlowCode { get; set; } = string.Empty; // F1...
        public double Value { get; set; }
        public double Tolerance { get; set; }
        public bool Active { get; set; } = true;
    }
}
