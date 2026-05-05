namespace lab6_data_service.Data.Entities
{
    public class PlantEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<NodeEntity> Nodes { get; set; } = new();
        public List<FlowEntity> Flows { get; set; } = new();
        public List<PeriodEntity> Periods { get; set; } = new();
    }
}
