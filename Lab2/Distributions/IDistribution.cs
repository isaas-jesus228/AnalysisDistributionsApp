using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2.Distributions
{
    /*!
     * \brief Интерфейс распрделения
     *
     * Интерфейс, который описывает некоторое распределение
     */

    interface IDistribution
    {
        /*!
         * Вычисляет значение функции распредления
         * \param x Аргумент функции распредления
         * \return Значение функции в точке x
         */
        abstract double FunctionDist(double x);

        /*!
         * Вычисляет значение функции плотности вероятности
         * \param x Аргумент функции плотности вероятности
         * \return Значение функции в точке x
         */
        abstract double DensityDist(double x);

        /*!
         * Вычисляет значение обратной функции распредления
         * \param y Аргумент обратной функции распредления
         * \return Значение функции в точке y
         */
        abstract double InverseFunctionDist(double y);

        abstract List<double> GetParameters();
    }
}
