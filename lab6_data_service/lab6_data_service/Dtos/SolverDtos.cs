namespace lab6_data_service.Dtos
{
    public class SolverFlowDto
    {
        public string Id { get; set; } = string.Empty;
        public string From { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;
        public double Value { get; set; }
        public double Tolerance { get; set; }
        public double Min { get; set; }
        public double Max { get; set; }
        public bool Active { get; set; }
    }

    public class SolverBalanceRequest
    {
        public List<SolverFlowDto> Flows { get; set; } = new();
        public List<string> BalanceNodes { get; set; } = new();
    }

    public class GrossErrorDetectionResult
    {
        public bool ErrorFound { get; set; }
        public string? FlowId { get; set; }
        public int? FlowIndex { get; set; }
        public double GLRMax { get; set; }
        public double ChiSquareLimit { get; set; }

        public List<string> ErrorFlowIds { get; set; } = new();
        public List<GrossErrorScenarioDto> Scenarios { get; set; } = new();
    }

    public class GrossErrorScenarioDto
    {
        public string FlowId { get; set; } = "";
        public int FlowIndex { get; set; }
        public double GLR { get; set; }
    }

    public class SolverBalanceResponse
    {
        public List<SolverFlowDto> BalancedFlows { get; set; } = new();
        public string Status { get; set; } = string.Empty;
        public double GlobalTestStatistic { get; set; }   // GT_original
        public double GlobalTestLimit { get; set; }       // GT_limit
        public double GlobalTestNormalized { get; set; }  // GTst

        public GrossErrorDetectionResult? GrossErrorDetection { get; set; }
    }
}
