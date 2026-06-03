using Lab2.Exceptions;

namespace Lab2.Distributions
{
    /*!
     * \brief Класс равномерного распределения
     *
     * Класс, который определяет интерфейс IDistribution и представляет равномерное распределение
     */
    class UniformDistribution : IDistribution
    {
        private double _a;
        private double _b;

        /*!
         * \param a Левая граница равномерного распредления
         * \param b Правая граница равномерного распределения
         */
        public UniformDistribution(double a, double b)
        {
            if (a > b) { throw new ParameterException("The parameters are set incorrectly"); }

            _a = a;
            _b = b;
        }

        public double FunctionDist(double x)
        {
            if (x < _a) { return 0; }
            else if (x >= _b) { return 1; }

            return (x - _a) / (_b - _a);
        }

        public double DensityDist(double x)
        {
            return (x >= _a && x <= _b) ? 
                    1 / (_b - _a) : 
                    0;
        }

        public double InverseFunctionDist(double y)
        {
            return _a + y * (_b - _a);
        }

        public List<double> GetParameters()
        {
            return new List<double> { _a, _b };
        }
    }
}
