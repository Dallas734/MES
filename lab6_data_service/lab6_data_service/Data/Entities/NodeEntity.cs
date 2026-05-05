namespace lab6_data_service.Data.Entities
{
    public class NodeEntity
    {
        public Guid Id { get; set; }
        public Guid PlantId { get; set; }
        public PlantEntity Plant { get; set; } = null!;

        public string Code { get; set; } = string.Empty; // A, B, C
        public string Label { get; set; } = string.Empty;
        public string Type { get; set; } = "balance"; // source | balance | sink

        public double X { get; set; }
        public double Y { get; set; }
    }
}
