namespace Lab2.Estimations
{
    /*!
     * \brief Абстрактный класс оценки выборки
     * 
     * Абстрактный класс, который представляет оценку выборки
     */
    abstract class Estimation
    {
        protected List<double> _listSample;
        protected double _hN;

        protected double _minValue;
        protected double _maxValue;
        protected double _step;
        protected int _count;

        /*!
         * \param listSample Список оцениваемой выборки
         * \param minX Левая граница подинтервалов оценки
         * \param maxX Правая граница подинтервалов границы
         * \param hN Коэффициент сглаживания
         */
        public Estimation(List<double> listSample, double minX, double maxX, double hN)
        {
            _listSample = listSample;
            _hN = hN;

            _count = _listSample.Count;
            _minValue = minX;
            _maxValue = maxX;

            _step = (_maxValue - _minValue) / _count;
        }

        /*!
         * Считает подинтервалы и соответствующие аргументам значения функции оценки
         * 
         * \return Кортеж из двух списков:
         *     listX - Список аргументов функции оценки
         *     listY - Список значений функции оценки
         */
        public (List<double> listX, List<double> listY) GetEstimationList()
        {
            List<double> resultY = new List<double>();
            List<double> resultX = new List<double>();

            double current = _minValue;

            for (int i = 0; i <= _count; i++)
            {
                double kernelSum = 0;

                foreach (double element in _listSample)
                {
                    kernelSum += EstimationKernelFunction((current - element) / _hN);
                }

                resultY.Add(EstimationFunction(kernelSum));
                resultX.Add(current);


                current += _step;
            }

            return (resultX, resultY);
        }

        /*!
         * Ядерная функция
         * 
         * \param x Аргумент ядерной функции
         * \return Значение ядерной функции
         */
        protected abstract double EstimationKernelFunction(double x);

        /*!
         * Функция оценки
         * 
         * \param kernelSum Алгебраическая сумма ядер
         * \return Значение функции оценки
         */
        protected abstract double EstimationFunction(double kernelSum);
    }
}
