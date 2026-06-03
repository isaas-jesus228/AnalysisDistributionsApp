using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using GraphClasses.Scalers;
using Lab2.GraphClasses.Scalers;

namespace Lab2.GraphClasses
{
    internal class Graph
    {
        private Canvas _parent;
        private List<double> _groupPoints = new List<double>();

        private IXScalable _xScaler;
        private IYScalable _yScaler;

        private bool _inited = false;

        private const double MARGIN = 50;

        private double _maxX;
        private double _maxY;
        private double _minX;
        private double _minY;

        public Graph(Canvas parent)
        {
            _parent = parent;

            _xScaler = new XLineScaler();
            _yScaler = new YLineScaler();
        }

        public void SetXScaler(string type)
        {
            switch (type)
            {
                case "line":
                    _xScaler = new XLineScaler();
                    break;

                case "log":
                    _xScaler = new XLogScaler();
                    break;

                default:
                    _xScaler = new XLineScaler();
                    break;
            }
        }

        public void SetYScaler(string type)
        {
            switch (type)
            {
                case "line":
                    _yScaler = new YLineScaler();
                    break;

                case "log":
                    _yScaler = new YLogScaler();
                    break;

                default:
                    _yScaler = new YLineScaler();
                    break;
            }
        }

        public void SetMaxX(double value)
        {
            _maxX = value;
        }

        public void SetMinX(double value)
        {
            _minX = value;
        }

        public void SetMaxY(double value)
        {
            _maxY = value;
        }

        public void SetMinY(double value)
        {
            _minY = value;
        }



        public void Clear()
        {
            _parent.Children.Clear();
            _groupPoints = new List<double>();

            _inited = false;
        }



        public void AddGroup(List<double> group)
        {
            _groupPoints = group;
        }

        public void PaintGraph(Brush br, int stroke)
        {
            List<double> points = _groupPoints;
            Polyline line = new();

            line.Points = new PointCollection();
            line.Stroke = br;
            line.StrokeThickness = stroke;

            for (int i = 0; i < points.Count; i++)
            {
                double height = _parent.ActualHeight - 2 * MARGIN;
                double wigth = _parent.ActualWidth - 2 * MARGIN;

                double y = _yScaler.ConvertToYCoord(points[i], height, _maxY - _minY) + MARGIN;
                double x = _xScaler.ConvertToXCoord(i + 1, wigth, _maxX - _minX) + MARGIN;
                
                if (!double.IsNaN(y) && double.IsNaN(x))
                {
                    line.Points.Add(new Point(x, y));
                }
            }

            int maxZ = _parent.Children
                        .OfType<UIElement>()
                        .Select(x => Panel.GetZIndex(x))
                        .DefaultIfEmpty(1)
                        .Max();

            Panel.SetZIndex(line, maxZ + 1);
            _parent.Children.Add(line);

            _groupPoints.Clear();
        }
    }
}
