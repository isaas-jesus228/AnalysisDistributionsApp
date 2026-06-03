using Lab2.Exceptions;

namespace Lab2.Distributions
{
    /*!
     * \brief Класс распределения Гамбеля
     *
     * Класс, который определяет интерфейс IDistribution и представляет распределение Гамбеля
     */
    class GumbelDistribution : IDistribution
    {
        private double _ratioScale;
        private double _ratioShift;

        /*!
         * \param shift Коэффициент сдвига распредления Гамбеля
         * \param scale Коэффициент масштаба распредления Гамбеля
         */
        public GumbelDistribution(double shift, double scale)
        {
            if (scale <= 0) { throw new ParameterException("The parameters are set incorrectly"); }

            _ratioScale = scale;
            _ratioShift = shift;
        }

        public double DensityDist(double x)
        {
            double z = (x - _ratioShift) / _ratioScale;
            double power = -(z + Math.Exp(-z));

            return (1/_ratioScale) * Math.Exp(power);
        }

        public double FunctionDist(double x)
        {
            double secPower = -(x - _ratioShift) / _ratioScale;
            double fPower = -Math.Exp(secPower);

            return Math.Exp(fPower);
        }

        public List<double> GetParameters()
        {
            return new List<double> { _ratioShift, _ratioScale };
        }

        public double InverseFunctionDist(double y)
        {
            return _ratioShift - _ratioScale * Math.Log(-Math.Log(y));
        }
    }
}
