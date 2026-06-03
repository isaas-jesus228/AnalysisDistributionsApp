using Lab2.Distributions;

namespace Lab2.Gen
{
    /*!
     * \brief Класс генератора
     * 
     * Класс генартора псевдо-случайных чисел по определённому распределению
     */
    class Generator
    {
        private Random rnd = new Random();
        private IDistribution _distribution;

        /*!
         * \param distribution Распределение на основе которого будет работать генератор
         */
        public Generator(IDistribution distribution)
        {
            _distribution = distribution;
        }

        /*!
         * Генерирует псевдо-случайное число на основе распределения
         * 
         * \return Сгенерированное число
         */
        public double Generate()
        {
            return _distribution.InverseFunctionDist(rnd.NextDouble());
        }

        /*!
         * Генерирует псевдо-случайную выборку на основе распределения
         * 
         * \param count Количество чисел в выборке
         * \return Сгенерированная выборка
         */
        public List<double> GenerateList(int count)
        {
            List<double> list = new List<double>();

            for (int i = 0; i < count; i++)
            {
                list.Add(Generate());
            }

            return list;
        }
    }
}
