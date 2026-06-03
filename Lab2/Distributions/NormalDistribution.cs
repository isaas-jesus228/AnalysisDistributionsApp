using Lab2.Exceptions;
using System;

namespace Lab2.Distributions
{
    /*!
     * \brief Класс нормального распределения
     *
     * Класс, который определяет интерфейс IDistribution и представляет нормальное распределение
     */
    class NormalDistribution : IDistribution
    {
        private double _ratioShift;
        private double _ratioScale;

        private double _accuracy = 0.0001;

        /*!
         * \param shift Коэффициент сдвига нормального распредления
         * \param scale Коэффициент масштаба нормального распредления
         */
        public NormalDistribution(double shift, double scale)
        {
            if (scale <= 0) { throw new ParameterException("The parameters are set incorrectly"); }

            _ratioShift = shift;
            _ratioScale = scale;
        }

        public double FunctionDist(double x)
        {
            double z = (x - _ratioShift) / _ratioScale;

            if (z <= 0)
            {
                return 0.852 * Math.Exp(-Math.Pow((-z + 1.5774) / 2.0637, 2.34));
            }

            return 1 - 0.852 * Math.Exp(-Math.Pow((z + 1.5774) / 2.0637, 2.34));
        }

        public double DensityDist(double x)
        {
            double pow = (x - _ratioShift) * (x - _ratioShift);

            double ratio = 1 / (_ratioScale * Math.Sqrt(2 * Math.PI));
            double exp = Math.Exp((-pow) / (2 * _ratioScale * _ratioScale));

            return ratio * exp;
        }

        public double InverseFunctionDist(double y)
        {
            return _ratioShift + 4.91 * _ratioScale * (Math.Pow(y, 0.14) - Math.Pow(1 - y, 0.14));
        }

        public List<double> GetParameters()
        {
            return new List<double> { _ratioShift, _ratioScale };
        }
    }
}
