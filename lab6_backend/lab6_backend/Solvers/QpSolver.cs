using Accord.Math.Optimization;
using lab6_backend.Models;

namespace lab6_backend.Solvers
{
    public class SolverComputationResult
    {
        public List<FlowDto> BalancedFlows { get; set; } = new();
        public double[,] Aeq { get; set; } = new double[0, 0];
        public GrossErrorDetectionResult GrossErrorDetection { get; set; } = new();

        public bool IsSolved { get; set; }
        public string Status { get; set; } = "optimal";
    }

    public class GrossErrorDetectionResult
    {
        public bool ErrorFound { get; set; }
        public string? FlowId { get; set; }
        public int? FlowIndex { get; set; }
        public double GLRMax { get; set; }

        // Оставляем для совместимости с фронтом, но для GLR больше не используем.
        public double ChiSquareLimit { get; set; } = 1.0;

        public List<string> ErrorFlowIds { get; set; } = new();
        public List<GrossErrorScenarioDto> Scenarios { get; set; } = new();

        public int IterationsCount { get; set; }
        public double LastNormalizedGLR { get; set; }
    }

    public class GrossErrorScenarioDto
    {
        public int Iteration { get; set; }
        public string FlowId { get; set; } = "";
        public int FlowIndex { get; set; }
        public double GLR { get; set; }

        // Теперь это то же самое, что GLR.
        public double NormalizedGLR { get; set; }

        public bool Selected { get; set; }
    }

    public class QpSolver
    {
        private const double IgnoredWeight = 1e-12;
        private const double GlrStopLimit = 1.0;
        private const double GlrEqualEps = 1e-6;

        public SolverComputationResult Solve(BalanceRequest request)
        {
            var flows = request.Flows.Select(CloneFlow).ToList();
            var balanceNodes = request.BalanceNodes;

            double[,] originalAeq = BuildAeq(flows, balanceNodes);

            var ged = DetectGrossErrorIteratively(flows, balanceNodes);

            // Итоговый баланс считаем только по исходной схеме.
            if (!TrySolveInternal(flows.Select(CloneFlow).ToList(), originalAeq, out var finalSolution))
            {
                return new SolverComputationResult
                {
                    IsSolved = false,
                    Status = "infeasible",
                    BalancedFlows = flows.Select(CloneFlow).ToList(),
                    Aeq = originalAeq,
                    GrossErrorDetection = ged
                };
            }

            var output = new List<FlowDto>();

            for (int i = 0; i < flows.Count; i++)
            {
                output.Add(new FlowDto
                {
                    Id = flows[i].Id,
                    From = flows[i].From,
                    To = flows[i].To,
                    Value = finalSolution[i],
                    Tolerance = flows[i].Tolerance,
                    Min = flows[i].Min,
                    Max = flows[i].Max,
                    Active = flows[i].Active
                });
            }

            return new SolverComputationResult
            {
                IsSolved = true,
                Status = ged.ErrorFound ? "warning" : "optimal",
                BalancedFlows = output,
                Aeq = originalAeq,
                GrossErrorDetection = ged
            };
        }

        private static GrossErrorDetectionResult DetectGrossErrorIteratively(
            List<FlowDto> originalFlows,
            List<string> balanceNodes)
        {
            var selectedErrorFlowIds = new List<string>();
            var allScenarios = new List<GrossErrorScenarioDto>();

            double globalBestGlr = 0.0;
            double lastGlr = 0.0;
            int iteration = 1;

            while (true)
            {
                var currentFlows = BuildFlowsWithErrorFlows(
                    originalFlows,
                    selectedErrorFlowIds
                );

                double gtBefore = CalculateGlobalTestOriginal(
                    currentFlows,
                    balanceNodes
                );

                var iterationScenarios = new List<GrossErrorScenarioDto>();

                for (int k = 0; k < originalFlows.Count; k++)
                {
                    var candidate = originalFlows[k];

                    if (!candidate.Active)
                        continue;

                    if (selectedErrorFlowIds.Contains(candidate.Id))
                        continue;

                    var scenarioFlows = BuildFlowsWithErrorFlows(
                        originalFlows,
                        selectedErrorFlowIds
                    );

                    AddArtificialErrorFlow(scenarioFlows, candidate);

                    double gtAfter = CalculateGlobalTestOriginal(
                        scenarioFlows,
                        balanceNodes
                    );

                    double glr = gtBefore - gtAfter;
                    glr = Math.Max(0.0, glr);

                    var scenario = new GrossErrorScenarioDto
                    {
                        Iteration = iteration,
                        FlowId = candidate.Id,
                        FlowIndex = k,
                        GLR = glr,
                        NormalizedGLR = glr,
                        Selected = false
                    };

                    iterationScenarios.Add(scenario);
                    allScenarios.Add(scenario);

                    if (glr > globalBestGlr)
                        globalBestGlr = glr;
                }

                if (iterationScenarios.Count == 0)
                    break;

                double maxGlr = iterationScenarios.Max(s => s.GLR);
                lastGlr = maxGlr;

                if (maxGlr <= GlrStopLimit)
                    break;

                var bestScenarios = iterationScenarios
                    .Where(s => Math.Abs(s.GLR - maxGlr) <= GlrEqualEps)
                    .OrderBy(s => s.FlowIndex)
                    .ToList();

                foreach (var scenario in bestScenarios)
                {
                    scenario.Selected = true;

                    if (!selectedErrorFlowIds.Contains(scenario.FlowId))
                        selectedErrorFlowIds.Add(scenario.FlowId);
                }

                iteration++;

                if (iteration > originalFlows.Count)
                    break;
            }

            var selectedScenarios = allScenarios
                .Where(s => selectedErrorFlowIds.Contains(s.FlowId))
                .OrderByDescending(s => s.GLR)
                .ToList();

            return new GrossErrorDetectionResult
            {
                ErrorFound = selectedErrorFlowIds.Count > 0,
                FlowId = selectedScenarios.FirstOrDefault()?.FlowId,
                FlowIndex = selectedScenarios.FirstOrDefault()?.FlowIndex,
                GLRMax = globalBestGlr,
                ChiSquareLimit = 1.0,
                ErrorFlowIds = selectedErrorFlowIds,
                Scenarios = allScenarios
                    .OrderBy(s => s.Iteration)
                    .ThenByDescending(s => s.GLR)
                    .ToList(),
                IterationsCount = iteration,
                LastNormalizedGLR = lastGlr
            };
        }

        private static double CalculateGlobalTestOriginal(
            List<FlowDto> flows,
            List<string> balanceNodes)
        {
            const double coefDelta = 1.96;

            double[,] aeq = BuildAeq(flows, balanceNodes);

            int n = flows.Count;

            double[] x0 = flows.Select(f => f.Value).ToArray();
            double[] absTols = flows.Select(f => f.Tolerance).ToArray();
            bool[] isMeasured = flows.Select(f => f.Active).ToArray();

            var xStd = new double[n];

            double maxX0 = x0.Length > 0
                ? x0.Max(v => Math.Abs(v))
                : 1.0;

            for (int i = 0; i < n; i++)
            {
                xStd[i] = absTols[i] / coefDelta;

                if (!isMeasured[i])
                    xStd[i] = 100.0 * maxX0;
            }

            var xSigma = new double[n, n];

            for (int i = 0; i < n; i++)
                xSigma[i, i] = xStd[i] * xStd[i];

            double[] r = Multiply(aeq, x0);

            double[,] v = Multiply(
                Multiply(aeq, xSigma),
                Transpose(aeq)
            );

            double[,] vInv = PseudoInverse(v);

            double[] vr = Multiply(vInv, r);

            return Dot(r, vr);
        }

        private static bool TrySolveInternal(
            List<FlowDto> flows,
            double[,] aeq,
            out double[] solution)
        {
            try
            {
                solution = SolveInternal(flows, aeq);
                return true;
            }
            catch
            {
                solution = Array.Empty<double>();
                return false;
            }
        }

        private static FlowDto CloneFlow(FlowDto f)
        {
            return new FlowDto
            {
                Id = f.Id,
                From = f.From,
                To = f.To,
                Value = f.Value,
                Tolerance = f.Tolerance,
                Min = f.Min,
                Max = f.Max,
                Active = f.Active
            };
        }

        private static List<FlowDto> BuildFlowsWithErrorFlows(
            List<FlowDto> originalFlows,
            List<string> errorFlowIds)
        {
            var result = originalFlows.Select(CloneFlow).ToList();

            foreach (var flowId in errorFlowIds)
            {
                var sourceFlow = originalFlows.First(f => f.Id == flowId);
                AddArtificialErrorFlow(result, sourceFlow);
            }

            return result;
        }

        private static void AddArtificialErrorFlow(
            List<FlowDto> flows,
            FlowDto sourceFlow)
        {
            double maxAbsValue = flows.Max(f =>
                Math.Max(
                    Math.Abs(f.Value),
                    Math.Max(Math.Abs(f.Min), Math.Abs(f.Max))
                )
            );

            double artificialLimit = Math.Max(10000.0, maxAbsValue * 100.0);

            flows.Add(new FlowDto
            {
                Id = $"ERR_{sourceFlow.Id}",
                From = sourceFlow.From,
                To = sourceFlow.To,
                Value = 0.0,
                Tolerance = 1_000_000.0,
                Min = -artificialLimit,
                Max = artificialLimit,
                Active = false
            });
        }

        private static double[] SolveInternal(
            List<FlowDto> flows,
            double[,] aeq)
        {
            int n = flows.Count;
            int m = aeq.GetLength(0);

            double[,] H = new double[n, n];
            double[] f = new double[n];

            for (int i = 0; i < n; i++)
            {
                double w;

                if (!flows[i].Active)
                {
                    w = IgnoredWeight;
                }
                else
                {
                    double tol = flows[i].Tolerance;
                    w = 1.0 / (tol * tol);
                }

                H[i, i] = 2.0 * w;
                f[i] = -2.0 * flows[i].Value * w;
            }

            var objective = new QuadraticObjectiveFunction(H, f);
            var constraints = new List<LinearConstraint>();

            for (int i = 0; i < m; i++)
            {
                double[] row = new double[n];

                for (int j = 0; j < n; j++)
                    row[j] = aeq[i, j];

                constraints.Add(new LinearConstraint(n)
                {
                    CombinedAs = row,
                    ShouldBe = ConstraintType.EqualTo,
                    Value = 0
                });
            }

            for (int i = 0; i < n; i++)
            {
                double[] minRow = new double[n];
                minRow[i] = 1;

                constraints.Add(new LinearConstraint(n)
                {
                    CombinedAs = minRow,
                    ShouldBe = ConstraintType.GreaterThanOrEqualTo,
                    Value = flows[i].Min
                });

                double[] maxRow = new double[n];
                maxRow[i] = 1;

                constraints.Add(new LinearConstraint(n)
                {
                    CombinedAs = maxRow,
                    ShouldBe = ConstraintType.LesserThanOrEqualTo,
                    Value = flows[i].Max
                });
            }

            var solver = new GoldfarbIdnani(objective, constraints);

            if (!solver.Minimize())
                throw new Exception("No solution found");

            return solver.Solution;
        }

        public static double[,] BuildAeq(
            List<FlowDto> flows,
            List<string> balanceNodes)
        {
            int n = flows.Count;
            int m = balanceNodes.Count;

            double[,] aeq = new double[m, n];

            for (int i = 0; i < m; i++)
            {
                string node = balanceNodes[i];

                for (int j = 0; j < n; j++)
                {
                    if (flows[j].To == node)
                        aeq[i, j] += 1;

                    if (flows[j].From == node)
                        aeq[i, j] -= 1;
                }
            }

            return aeq;
        }

        private static double[] Multiply(double[,] matrix, double[] vector)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            var result = new double[rows];

            for (int i = 0; i < rows; i++)
            {
                double sum = 0.0;
                for (int j = 0; j < cols; j++)
                    sum += matrix[i, j] * vector[j];

                result[i] = sum;
            }

            return result;
        }

        private static double[,] Multiply(double[,] a, double[,] b)
        {
            int aRows = a.GetLength(0);
            int aCols = a.GetLength(1);
            int bRows = b.GetLength(0);
            int bCols = b.GetLength(1);

            if (aCols != bRows)
                throw new InvalidOperationException("Matrix dimensions do not match.");

            var result = new double[aRows, bCols];

            for (int i = 0; i < aRows; i++)
            {
                for (int j = 0; j < bCols; j++)
                {
                    double sum = 0.0;
                    for (int k = 0; k < aCols; k++)
                        sum += a[i, k] * b[k, j];

                    result[i, j] = sum;
                }
            }

            return result;
        }

        private static double[,] Transpose(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            var result = new double[cols, rows];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    result[j, i] = matrix[i, j];
            }

            return result;
        }

        private static double Dot(double[] a, double[] b)
        {
            if (a.Length != b.Length)
                throw new InvalidOperationException("Vector dimensions do not match.");

            double sum = 0.0;

            for (int i = 0; i < a.Length; i++)
                sum += a[i] * b[i];

            return sum;
        }

        private static double[,] PseudoInverse(double[,] matrix)
        {
            var m = MathNet.Numerics.LinearAlgebra.Double.DenseMatrix.OfArray(matrix);
            return m.PseudoInverse().ToArray();
        }
    }
}