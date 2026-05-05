using lab6_backend.Models;
using lab6_backend.Solvers;

namespace lab6_backend.Services
{
    public class BalanceService : IBalanceService
    {
        private readonly QpSolver _solver = new();
        private readonly GlobalTestService _globalTestService = new();

        public BalanceResponse Solve(BalanceRequest request)
        {
            //if (request.Flows == null || request.Flows.Count == 0)
            //    throw new ArgumentException("Flows are required");

            //if (request.BalanceNodes == null || request.BalanceNodes.Count == 0)
            //    throw new ArgumentException("At least one balance node is required");

            //if (request.Flows.Any(f => f.Tolerance <= 0))
            //    throw new ArgumentException("Tolerance must be greater than zero");

            //if (request.Flows.Any(f => f.Min > f.Max))
            //    throw new ArgumentException("Flow min cannot be greater than max");

            // Aeq строится ДО солвера
            var aeq = QpSolver.BuildAeq(
                request.Flows,
                request.BalanceNodes
            );

            // Данные для глобального теста
            var x0 = request.Flows.Select(f => f.Value).ToArray();
            var absTols = request.Flows.Select(f => f.Tolerance).ToArray();
            var isMeasured = request.Flows.Select(f => f.Active).ToArray();

            // Глобальный тест считается ВСЕГДА
            var gt = _globalTestService.Calculate(
                x0,
                absTols,
                isMeasured,
                aeq
            );

            SolverComputationResult solverResult;

            try
            {
                solverResult = _solver.Solve(request);
            }
            catch (Exception)
            {
                return new BalanceResponse
                {
                    BalancedFlows = new List<FlowDto>(),
                    Status = "infeasible",

                    // Даже если баланс не свёлся —
                    // глобальный тест уже рассчитан
                    GlobalTestStatistic = gt.GTOriginal,
                    GlobalTestLimit = gt.GTLimit,
                    GlobalTestNormalized = gt.GTst,

                    GrossErrorDetection = new GrossErrorDetectionResult
                    {
                        ErrorFound = false
                    }
                };
            }

            string status;


            if (!solverResult.IsSolved)
            {
                status = "infeasible";
            }
            else if (solverResult.GrossErrorDetection.ErrorFound)
            {
                status = "infeasible";
            }
            else if (gt.GTst > 1.0)
            {
                status = "error";
            }
            else
            {
                status = "optimal";
            }

            return new BalanceResponse
            {
                BalancedFlows = solverResult.BalancedFlows,
                Status = status,

                GlobalTestStatistic = gt.GTOriginal,
                GlobalTestLimit = gt.GTLimit,
                GlobalTestNormalized = gt.GTst,

                GrossErrorDetection = solverResult.GrossErrorDetection
            };
        }
    }
}