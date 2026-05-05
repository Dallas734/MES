using lab6_backend.Solvers;

namespace lab6_backend.Models
{
    public class BalanceResponse
    {
        public List<FlowDto> BalancedFlows { get; set; } = new();
        public string Status { get; set; } = "";

        public double GlobalTestStatistic { get; set; }   // GT_original
        public double GlobalTestLimit { get; set; }       // GT_limit
        public double GlobalTestNormalized { get; set; }  // GTstz

        public GrossErrorDetectionResult? GrossErrorDetection { get; set; }
    }
}
