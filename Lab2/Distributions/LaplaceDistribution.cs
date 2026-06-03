using Lab2.Exceptions;

namespace Lab2.Distributions
{
    /*!
     * \brief Класс распределения Лапласа
     *
     * Класс, который определяет интерфейс IDistribution и представляет распределение Лапласа
     */
    class LaplaceDistribution : IDistribution
    {
        private double _ratioScale;
        private double _ratioShift;

        /*!
         * \param shift Коэффициент сдвига распредления Лапласа
         * \param scale Коэффициент масштаба распредления Лапласа
         */
        public LaplaceDistribution(double shift, double scale)
        {
            if (scale <= 0) { throw new ParameterException("The parameters are set incorrectly"); }

            _ratioScale = scale;
            _ratioShift = shift;
        }

        public double DensityDist(double x)
        {
            return (_ratioScale / 2) * Math.Exp(-_ratioScale * Math.Abs(x - _ratioShift));
        }

        public double FunctionDist(double x)
        {
            if (x <= _ratioShift)
            {
                return 0.5 * Math.Exp(_ratioScale * (x - _ratioShift));
            }

            else
            {
                return 1 - 0.5 * Math.Exp(-_ratioScale * (x - _ratioShift));
            }
        }

        public double InverseFunctionDist(double y)
        {
            if (y <= 0.5)
            {
                return _ratioShift + Math.Log(2 * y) / _ratioScale;
            }

            else
            {
                return _ratioShift - Math.Log(2 - 2 * y) / _ratioScale;
            }
        }

        public List<double> GetParameters()
        {
            return new List<double> { _ratioShift, _ratioScale };
        }
    }
}
