namespace lab6_data_service.Dtos
{
    public class UpdateMeasurementsRequest
    {
        public List<FlowMeasurementDto> Measurements { get; set; } = new();
    }
}
