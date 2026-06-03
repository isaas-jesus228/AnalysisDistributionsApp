namespace Lab2.Estimations
{
    /*!
     * \brief Класс эмперической функции распределения
     * 
     * Класс определяющий функцию оценки и ядерную функцию эмперической функции распределения
     */
    class EmpericalDistributionFunction : Estimation
    {
        /*!
         * \param listSample Список оцениваемой выборки
         * \param minX Левая граница подинтервалов оценки
         * \param maxX Правая граница подинтервалов границы
         * \param hN Коэффициент сглаживаниям (СТРОГО РЕКОМЕНДУЕТСЯ ЗНАЧЕНИЕ РАВНОЕ 1)
         */
        public EmpericalDistributionFunction(List<double> listSample, double minX, double maxX, double hN = 1) : base(listSample, minX, maxX, hN) { }

        protected override double EstimationFunction(double kernelSum)
        {
            return 1.0 / _count * kernelSum;
        }

        protected override double EstimationKernelFunction(double x)
        {
            return (x < 0) ? 0 : 1;
        }
    }
}
