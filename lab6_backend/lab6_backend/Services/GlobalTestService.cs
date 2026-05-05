using MathNet.Numerics.Distributions;

namespace lab6_backend.Services
{
    public class GlobalTestResult
    {
        public double GTOriginal { get; set; }
        public double GTLimit { get; set; }
        public double GTst { get; set; }
    }

    public class GlobalTestService
    {
        public GlobalTestResult Calculate(
            double[] x0,
            double[] absTols,
            bool[] isMeasured,
            double[,] aeq)
        {
            const double coefDelta = 1.96;
            const double alpha = 0.05;

            int flowCount = x0.Length;
            int eqCount = aeq.GetLength(0);

            var xStd = new double[flowCount];
            double maxX0 = x0.Length > 0 ? x0.Max(Math.Abs) : 0.0;

            for (int i = 0; i < flowCount; i++)
            {
                xStd[i] = absTols[i] / coefDelta;

                if (!isMeasured[i])
                {
                    xStd[i] = Math.Pow(10, 2) * maxX0;
                }
            }

            // xSigma = diag(xStd^2)
            var xSigma = new double[flowCount, flowCount];
            for (int i = 0; i < flowCount; i++)
            {
                xSigma[i, i] = xStd[i] * xStd[i];
            }

            // r = Aeq * x0
            var r = Multiply(aeq, x0);

            // V = Aeq * xSigma * Aeq'
            var temp = Multiply(aeq, xSigma);
            var aeqT = Transpose(aeq);
            var v = Multiply(temp, aeqT);

            // GT_original = r' * pinv(V) * r
            var vPseudoInv = PseudoInverse(v);
            var vr = Multiply(vPseudoInv, r);
            double gtOriginal = Dot(r, vr);

            int degreeOfFreedom = eqCount;
            double gtLimit = ChiSquared.InvCDF(degreeOfFreedom, 1 - alpha);

            double gtst =
                gtOriginal == 0.0 && gtLimit == 0.0
                    ? 0.0
                    : gtOriginal / gtLimit;

            return new GlobalTestResult
            {
                GTOriginal = gtOriginal,
                GTLimit = gtLimit,
                GTst = gtst
            };
        }

        private static double[] Multiply(double[,] matrix, double[] vector)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            var result = new double[rows];

            for (int i = 0; i < rows; i++)
            {
                double sum = 0;
                for (int j = 0; j < cols; j++)
                {
                    sum += matrix[i, j] * vector[j];
                }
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
                    double sum = 0;
                    for (int k = 0; k < aCols; k++)
                    {
                        sum += a[i, k] * b[k, j];
                    }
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
                {
                    result[j, i] = matrix[i, j];
                }
            }

            return result;
        }

        private static double Dot(double[] a, double[] b)
        {
            if (a.Length != b.Length)
                throw new InvalidOperationException("Vector dimensions do not match.");

            double sum = 0;
            for (int i = 0; i < a.Length; i++)
            {
                sum += a[i] * b[i];
            }

            return sum;
        }

        private static double[,] PseudoInverse(double[,] matrix)
        {
            var m = MathNet.Numerics.LinearAlgebra.Double.DenseMatrix.OfArray(matrix);
            return m.PseudoInverse().ToArray();
        }
    }
}
