using Lab2.Exceptions;

namespace Lab2.Distributions
{
    /*!
     * \brief Класс экспоненциального распределения
     *
     * Класс, который определяет интерфейс IDistribution и представляет экспоненциальное распределение
     */
    class ExponentialDistribution : IDistribution
    {
        private double _inverseRatioScale;

        /*!
         * \param inverseScale Обратный коэффициент масштаба экспоненциального распредления
         */
        public ExponentialDistribution(double inverseScale)
        {
            if (inverseScale <= 0) { throw new ParameterException("The parameters are set incorrectly"); }

            _inverseRatioScale = inverseScale;
        }

        public double DensityDist(double x)
        {
            return _inverseRatioScale * Math.Exp(-_inverseRatioScale * x);
        }

        public double FunctionDist(double x)
        {
            return 1 - Math.Exp(-_inverseRatioScale * x);
        }

        public List<double> GetParameters()
        {
            return new List<double> { _inverseRatioScale };
        }

        public double InverseFunctionDist(double y)
        {
            return -(Math.Log(y) / _inverseRatioScale);
        }
    }
}
