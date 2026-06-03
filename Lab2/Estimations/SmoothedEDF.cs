namespace Lab2.Estimations
{
    /*!
     * \brief Класс сглаженной эмперической функции распределения
     * 
     * Класс определяющий функцию оценки и ядерную функцию сглаженной эмперической функции распределения
     */
    class SmoothedEDF : Estimation
    {
        public SmoothedEDF(List<double> listSample, double minX, double maxX, double hN) : base(listSample, minX, maxX, hN) { }

        protected override double EstimationFunction(double kernelSum)
        {
            return 1.0 / _count * kernelSum;
        }

        protected override double EstimationKernelFunction(double x)
        {
            if (x < -1)
            {
                return 0;
            }
            else if (x > 1)
            {
                return 1;
            }
            return 0.5 + 0.75 * (x - (x*x*x) / 3);
        }
    }
}
