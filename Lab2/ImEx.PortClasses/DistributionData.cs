using Lab2.Distributions;

namespace Lab2.ImEx.PortClasses
{
    public class DistributionData
    {
        public int XStart { get; set; }
        public int XEnd { get; set; }

        public double SmoothRatio { get; set; }

        public int CountSample { get; set; }

        public List<double>[] FunctionDist { get; set; }
        public List<double>[] EDF { get; set; }
        public List<double>[] SEDF { get; set; }

        public List<double>[] DensityDist { get; set; }
        public List<double>[] EPR { get; set; }
        public List<double>[] Hist { get; set; }

        public DistributionData(int xStart, int xEnd, double smoothRatio, int countSample,
                List<double>[] functionDist, List<double>[] edf, List<double>[] sedf,
                List<double>[] densityDist, List<double>[] hist, List<double>[] epr)
        {
            XStart = xStart;
            XEnd = xEnd;

            SmoothRatio = smoothRatio;

            CountSample = countSample;

            FunctionDist = functionDist;
            EDF = edf;
            SEDF = sedf;

            DensityDist = densityDist;
            Hist = hist;
            EPR = epr;
        }
    }
}
