using Lab2.Exceptions;

namespace Lab2.Distributions
{
    /*!
     * \brief Класс распределения Коши
     *
     * Класс, который определяет интерфейс IDistribution и представляет распределение Коши
     */
    class CauchyDistribution : IDistribution
    {
        private double _ratioScale;
        private double _ratioShift;

        /*!
         * \param shift Коэффициент сдвига распредления Коши
         * \param scale Коэффициент масштаба распредления Коши
         */
        public CauchyDistribution(double shift, double scale)
        {
            if (scale <= 0) { throw new ParameterException("The parameters are set incorrectly"); }

            _ratioScale = scale;
            _ratioShift = shift;
        }

        public double DensityDist(double x)
        {
            double pow = ((x - _ratioShift) / _ratioScale) * ((x - _ratioShift) / _ratioScale);
            
            return 1 / (Math.PI * _ratioScale * (1 + pow));
        }

        public double FunctionDist(double x)
        {
            return (1 / Math.PI) * Math.Atan((x - _ratioShift) / _ratioScale) + 0.5;
        }

        public List<double> GetParameters()
        {
            return new List<double> { _ratioShift, _ratioScale };
        }

        public double InverseFunctionDist(double y)
        {
            return _ratioShift + _ratioScale * Math.Tan(Math.PI * (y - 0.5));
        }
    }
}
