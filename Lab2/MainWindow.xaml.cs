using Lab2.Distributions;
using Lab2.Estimations;
using Lab2.Exceptions;
using Lab2.Gen;
using Lab2.ImEx.PortClasses;
using Lab2.ImEx.PortClasses.Importer;
using Lab2.ImEx.PortClasses.Exporter;
using System.Diagnostics;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Lab2
{
    public partial class MainWindow : Window
    {
        private SessionData _sessionData = new SessionData();

        public double hN { get; set; }

        public MainWindow()
        {
            InitializeComponent();
        }

        public void SetSession(SessionData session)
        {
            _sessionData = session;
        }

        public SessionData GetSession()
        {
            return _sessionData;
        }

        public void Refresh()
        {
            Function.Plot.Axes.AutoScale();
            Density.Plot.Axes.AutoScale();

            Function.Refresh();
            Density.Refresh();
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            _sessionData.ClearSession();

            Density.Plot.Clear();
            Function.Plot.Clear();

            Refresh();
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            int x0;
            int x1;
            int count;
            int сountSubInterval;

            IDistribution distribution;

            try
            {
                x0 = Convert.ToInt32(LeftBorder.Text);
                x1 = Convert.ToInt32(RightBorder.Text);
                hN = Convert.ToDouble(HNParameter.Text);
                count = Convert.ToInt32(Count.Text);
                сountSubInterval = (int)(1 + Math.Floor(Math.Log2(count)));
            }
            catch
            {
                MessageBox.Show("Неправильный вид введённых значений",
                        "Error", MessageBoxButton.OK,
                        MessageBoxImage.Error);
                return;
            }

            if (x1 <= x0)
            {
                MessageBox.Show("x1 не может быть меньше или равно x0",
                        "Error", MessageBoxButton.OK,
                        MessageBoxImage.Error);
                return;
            }

            switch (((TabItem)tabControl.SelectedItem).Header)
            {
                case "Равномерное":
                    double a;
                    double b;

                    try
                    {
                        a = Convert.ToDouble(UniformLeftPosition.Text);
                        b = Convert.ToDouble(UniformRightPosition.Text);

                        distribution = new UniformDistribution(a, b);
                    }
                    catch (ParameterException)
                    {
                        MessageBox.Show("Параметры не соблюдают необходимые условия",
                                "Error", MessageBoxButton.OK,
                                MessageBoxImage.Error);

                        return;
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Неправильный вид введённых значений",
                            "Error", MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    break;

                case "Нормальное":
                    double normalShift;
                    double normalScale;

                    try
                    {
                        normalShift = Convert.ToDouble(NormalShift.Text);
                        normalScale = Convert.ToDouble(NormalScale.Text);

                        distribution = new NormalDistribution(normalShift, normalScale);
                    }
                    catch (ParameterException)
                    {
                        MessageBox.Show("Параметры не соблюдают необходимые условия",
                                "Error", MessageBoxButton.OK,
                                MessageBoxImage.Error);

                        return;
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Неправильный вид введённых значений",
                            "Error", MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    break;

                case "Экспоненциальное":
                    double expScale;

                    try
                    {
                        expScale = Convert.ToDouble(ExpScale.Text);

                        distribution = new ExponentialDistribution(expScale);

                        x0 = 0;
                    }
                    catch (ParameterException)
                    {
                        MessageBox.Show("Параметры не соблюдают необходимые условия",
                                "Error", MessageBoxButton.OK,
                                MessageBoxImage.Error);

                        return;
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Неправильный вид введённых значений",
                                "Error", MessageBoxButton.OK,
                                MessageBoxImage.Error);

                        return;
                    }

                    break;

                case "Лаплас":
                    double laplaceShift;
                    double laplaceScale;

                    try
                    {
                        laplaceShift = Convert.ToDouble(LaplaceShift.Text);
                        laplaceScale = Convert.ToDouble(LaplaceScale.Text);

                        distribution = new LaplaceDistribution(laplaceShift, laplaceScale);
                    }
                    catch (ParameterException)
                    {
                        MessageBox.Show("Параметры не соблюдают необходимые условия",
                                "Error", MessageBoxButton.OK,
                                MessageBoxImage.Error);

                        return;
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Неправильный вид введённых значений",
                            "Error", MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    break;

                case "Коши":
                    double cauchyShift;
                    double cauchyScale;

                    try
                    {
                        cauchyShift = Convert.ToDouble(CauchyShift.Text);
                        cauchyScale = Convert.ToDouble(CauchyScale.Text);

                        distribution = new CauchyDistribution(cauchyShift, cauchyScale);
                    }
                    catch (ParameterException)
                    {
                        MessageBox.Show("Параметры не соблюдают необходимые условия",
                                "Error", MessageBoxButton.OK,
                                MessageBoxImage.Error);

                        return;
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Неправильный вид введённых значений",
                            "Error", MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    break;

                case "Гамбель":
                    double gumbelShift;
                    double gumbelScale;

                    try
                    {
                        gumbelShift = Convert.ToDouble(GumbelShift.Text);
                        gumbelScale = Convert.ToDouble(GumbelScale.Text);

                        distribution = new GumbelDistribution(gumbelShift, gumbelScale);
                    }
                    catch (ParameterException)
                    {
                        MessageBox.Show("Параметры не соблюдают необходимые условия",
                                "Error", MessageBoxButton.OK,
                                MessageBoxImage.Error);

                        return;
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Неправильный вид введённых значений",
                            "Error", MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    break;

                default:
                    return;
            }

            List<double> listX = new List<double>();

            List<double> listDensityY = new List<double>();
            List<double> listFunctionY = new List<double>();

            List<double> listSample = new Generator(distribution).GenerateList(count);
            listSample.Sort();

            (List<double> listXEDF, List<double> listYEDF) EDF = new EmpericalDistributionFunction(listSample, x0, x1).GetEstimationList();
            (List<double> listXSEDF, List<double> listYSEDF) SEDF = new SmoothedEDF(listSample, x0, x1, hN).GetEstimationList();
            (List<double> listXEPR, List<double> listYEPR) EPR = new EstimationParzenRosenblatt(listSample, x0, x1, hN).GetEstimationList();
            (List<double> listXHE, List<double> listYHE) HE = new HistogrammEstimation(listSample, x0, x1, сountSubInterval).GetEstimationList();

            for (double i = x0; i <= x1; i += 0.01)
            {
                listX.Add(i);
                listDensityY.Add(distribution.DensityDist(i));
                listFunctionY.Add(distribution.FunctionDist(i));
            }

            //Истинные распредления
            var density = Density.Plot.Add.ScatterLine(listX, listDensityY);
            var function = Function.Plot.Add.ScatterLine(listX, listFunctionY);

            //Оценка ЭФР
            var functionEDF = Function.Plot.Add.ScatterLine(EDF.listXEDF, EDF.listYEDF);

            //Оценка СЭФР
            var functionSEDF = Function.Plot.Add.ScatterLine(SEDF.listXSEDF, SEDF.listYSEDF);

            //Оценка Гистограммами
            var densityHE = Density.Plot.Add.ScatterLine(HE.listXHE, HE.listYHE);

            //Оценка РП
            var densityEPR = Density.Plot.Add.ScatterLine(EPR.listXEPR, EPR.listYEPR);

            density.LineWidth = 3;
            function.LineWidth = 3;

            functionEDF.LineWidth = 2;
            functionSEDF.LineWidth = 2;
            densityEPR.LineWidth = 2;
            densityHE.LineWidth = 2;

            Refresh();

            List<double>[] pairFD = { listX, listFunctionY };
            List<double>[] pairEDF = { EDF.listXEDF, EDF.listYEDF };
            List<double>[] pairSEDF = { SEDF.listXSEDF, SEDF.listYSEDF };

            List<double>[] pairDD = { listX, listDensityY };
            List<double>[] pairHist = { HE.listXHE, HE.listYHE };
            List<double>[] pairEPR = { EPR.listXEPR, EPR.listYEPR };

            Debug.WriteLine("99%");

            _sessionData.AddData(new DistributionData(x0, x1, hN, count,
                    pairFD, pairEDF, pairSEDF,
                    pairDD, pairHist, pairEPR));
        }

        private void PNG_Save_Click(object sender, RoutedEventArgs e)
        {
            new ExporterPNG(Function.Plot, Density.Plot).Export();
        }
        private void JSON_Save_Click(object sender, RoutedEventArgs e)
        {
            new ExporterJSON(_sessionData).Export();
        }

        private void Load_Session_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Загрузить сессию",
                Filter = "JSON (*.json)|*.json",
                InitialDirectory = ""
            };

            dialog.ShowDialog();

            new ImporterSession(this, dialog.FileName).Import();
        }

        private void Load_Sample_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Загрузить сессию",
                Filter = "JSON (*.json)|*.json",
                InitialDirectory = ""
            };

            dialog.ShowDialog();

            try
            {
                hN = Convert.ToDouble(HNParameter.Text);
            }
            catch
            {
                MessageBox.Show("Неправильный вид введённых значений",
                        "Error", MessageBoxButton.OK,
                        MessageBoxImage.Error);
                return;
            }

            new ImporterSample(this, dialog.FileName).Import();
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            OpenButton.ContextMenu.PlacementTarget = OpenButton;
            OpenButton.ContextMenu.IsOpen = true;
        }

        double Average(List<double> sample)
        {
            return sample.Average();
        }

        double Variance(List<double> sample)
        {
            int count = sample.Count;
            double average = Average(sample);
            double sumSq = 0.0;

            foreach (double el in sample)
            {
                sumSq += (el - average) * (el - average);
            }

            return sumSq / (count - 1);
        }

        (double down, double top) StInterval(List<double> sample, double betta)
        {
            int count = sample.Count;

            double down = Average(sample) - betta * Variance(sample) / Math.Sqrt(count);
            double top = Average(sample) + betta * Variance(sample) / Math.Sqrt(count);

            return (down, top);
        }

        (double down, double top) NormalInterval(List<double> sample, double betta, double scale)
        {
            int count = sample.Count;

            double down = Average(sample) - betta * scale / Math.Sqrt(count);
            double top = Average(sample) + betta * scale / Math.Sqrt(count);

            return (down, top);
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}