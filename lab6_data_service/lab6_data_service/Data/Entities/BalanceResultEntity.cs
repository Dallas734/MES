namespace lab6_data_service.Data.Entities
{
    public class BalanceResultEntity
    {
        public Guid Id { get; set; }
        public Guid PeriodId { get; set; }
        public PeriodEntity Period { get; set; } = null!;

        public string FlowCode { get; set; } = string.Empty;
        public double BalancedValue { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
