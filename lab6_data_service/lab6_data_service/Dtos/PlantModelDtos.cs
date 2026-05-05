namespace lab6_data_service.Dtos
{
    public class PlantNodeDto
    {
        public string Id { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public double X { get; set; }
        public double Y { get; set; }
    }

    public class PlantFlowDto
    {
        public string Id { get; set; } = string.Empty;
        public string From { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;
        public double? Min { get; set; }
        public double? Max { get; set; }
        public double DefaultTolerance { get; set; }
    }

    public class PlantModelResponse
    {
        public Guid PlantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<PlantNodeDto> Nodes { get; set; } = new();
        public List<PlantFlowDto> Flows { get; set; } = new();
    }
}
