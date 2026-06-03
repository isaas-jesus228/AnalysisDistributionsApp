using Lab2.Estimations;
using ScottPlot.Plottables;
using ScottPlot.WPF;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace Lab2.ImEx.PortClasses.Importer
{
    public class ImporterSample
    {
        private MainWindow _parent;
        private string _path;

        public ImporterSample(MainWindow parent, string path)
        {
            _parent = parent;
            _path = path;
        }

        public void Import()
        {
            if (_path == "")
            {
                return;
            }

            SampleData sample;

            string json = File.ReadAllText(_path);

            try
            {
                sample = JsonSerializer.Deserialize<SampleData>(json);
            }
            catch
            {
                MessageBox.Show("Содержание файла не соответствует требованиям",
                        "Error", MessageBoxButton.OK,
                        MessageBoxImage.Error);
                return;
            }

            double hN = _parent.hN;
            int csi = (int)(1 + Math.Floor(Math.Log2(sample.Sample.Count))); ;

            (List<double> listX, List<double> listY) EDF = new EmpericalDistributionFunction(sample.Sample, sample.Sample.Min(), sample.Sample.Max()).GetEstimationList();
            (List<double> listX, List<double> listY) SEDF = new SmoothedEDF(sample.Sample, sample.Sample.Min(), sample.Sample.Max(), hN).GetEstimationList();

            (List<double> listX, List<double> listY) EPR = new EstimationParzenRosenblatt(sample.Sample, sample.Sample.Min(), sample.Sample.Max(), hN).GetEstimationList();
            (List<double> listX, List<double> listY) HE = new HistogrammEstimation(sample.Sample, sample.Sample.Min(), sample.Sample.Max(), csi).GetEstimationList();

            _parent.Density.Plot.Add.ScatterLine(HE.listX, HE.listY);
            _parent.Density.Plot.Add.ScatterLine(EPR.listX, EPR.listY);

            _parent.Function.Plot.Add.ScatterLine(EDF.listX, EDF.listY);
            _parent.Function.Plot.Add.ScatterLine(SEDF.listX, SEDF.listY);

            _parent.Refresh();
        }
    }
}
