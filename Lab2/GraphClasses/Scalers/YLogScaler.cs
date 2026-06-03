using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GraphClasses.Scalers;

namespace Lab2.GraphClasses.Scalers
{
    internal class YLogScaler : IYScalable
    {
        public double ConvertToYCoord(double value, double height, double interval)
        {
            if (value <= 0)
            {
                return double.NaN;
            }
            
            double logMin = 0;
            double logMax = Math.Log10(interval);

            double logValue = Math.Log10(value);

            double normalized = (logValue - logMin) / (logMax - logMin);

            return height * (1 - normalized);
        }
    }
}
