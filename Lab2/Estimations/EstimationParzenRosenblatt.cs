namespace Lab2.Estimations
{
    /*!
     * \brief Класс оценки Розенблатта-Парзена
     * 
     * Класс определяющий функцию оценки и ядерную функцию оценки Розенблатта-Парзена
     */
    class EstimationParzenRosenblatt : Estimation
    {

        public EstimationParzenRosenblatt(List<double> listSample, double minX, double maxX, double hN) : base(listSample, minX, maxX, hN) { }

        protected override double EstimationFunction(double kernelSum)
        {
            return 1.0 / (_count * _hN) * kernelSum;
        }

        protected override double EstimationKernelFunction(double x)
        {
            if (Math.Abs(x) >= 1)
                return 0;

            return (3.0 / 4.0) * (1.0 - x * x);
        }
    }
}
