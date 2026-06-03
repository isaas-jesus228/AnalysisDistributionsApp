using System.Diagnostics;

namespace Lab2.Estimations
{
    class HistogrammEstimation
    {
        private List<double> _listSample;
        private int _count;
        private double _intervalCount;
        private double _minX;
        private double _maxX;
        private double _step;

        public HistogrammEstimation(List<double> listSample, double minX, double maxX, int intervalCount)
        {
            _count = listSample.Count;
            _intervalCount = intervalCount;
            _minX = minX;
            _maxX = maxX;
            _step = (_maxX - _minX) / _intervalCount;

            _listSample = SplitSample(listSample, _minX, _maxX);
        }

        private List<double> SplitSample(List<double> list, double minX, double maxX)
        {
            return list.Where(x => (x >= minX && x < maxX)).ToList();
        }

        public (List<double> listX, List<double> listY) GetEstimationList()
        {
            List<double> listX = new List<double>();
            List<double> listY = new List<double>();

            double current = _minX;

            listX.Add(current);
            listY.Add(0);

            for (int i = 0; i < _intervalCount; i++)
            {
                int countSubList = SplitSample(_listSample, current, current + _step).Count;

                double y = countSubList / (_count * _step);

                listX.Add(current);
                listX.Add(current + _step);

                listY.Add(y);
                listY.Add(y);

                current += _step;
            }

            listX.Add(current);
            listY.Add(0);

            return (listX, listY);
        }
    }
}
