using ScottPlot.Plottables;
using ScottPlot.WPF;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace Lab2.ImEx.PortClasses.Importer
{
    public class ImporterSession
    {
        private MainWindow _parent;
        private string _path;

        public ImporterSession(MainWindow parent, string path)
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

            SessionData session;

            string json = File.ReadAllText(_path);

            try
            {
                session = JsonSerializer.Deserialize<SessionData>(json);
            }
            catch
            {
                MessageBox.Show("Содержание файла не соответствует требованиям",
                        "Error", MessageBoxButton.OK,
                        MessageBoxImage.Error);
                return;
            }

            _parent.SetSession(session);

            foreach (DistributionData distData in session.Session)
            {
                PlotGraph(_parent.Function, (distData.FunctionDist[0], distData.FunctionDist[1])).LineWidth = 3;
                PlotGraph(_parent.Function, (distData.EDF[0], distData.EDF[1])).LineWidth = 2;
                PlotGraph(_parent.Function, (distData.SEDF[0], distData.SEDF[1])).LineWidth = 2;

                PlotGraph(_parent.Density, (distData.DensityDist[0], distData.DensityDist[1])).LineWidth = 3;
                PlotGraph(_parent.Density, (distData.Hist[0], distData.Hist[1])).LineWidth = 2;
                PlotGraph(_parent.Density, (distData.EPR[0], distData.EPR[1])).LineWidth = 2;
            }

            _parent.Refresh();
        }

        private Scatter PlotGraph(WpfPlot plot, (List<double> listX, List<double> listY) lists)
        {
            return plot.Plot.Add.ScatterLine(lists.listX, lists.listY);
        }
    }
}
