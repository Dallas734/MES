namespace lab6_data_service.Dtos
{
    public class PeriodDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime StartedAt { get; set; }
        public DateTime EndedAt { get; set; }
    }

    public class FlowMeasurementDto
    {
        public string FlowId { get; set; } = string.Empty;
        public double Value { get; set; }
        public double Tolerance { get; set; }
        public bool Active { get; set; }

        public double Min { get; set; }

        public double Max { get; set; }
    }

    public class PeriodDataResponse
    {
        public Guid PeriodId { get; set; }
        public List<FlowMeasurementDto> Measurements { get; set; } = new();
    }
}
