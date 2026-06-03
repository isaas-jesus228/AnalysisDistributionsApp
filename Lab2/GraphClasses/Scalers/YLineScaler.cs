using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GraphClasses.Scalers;

namespace Lab2.GraphClasses.Scalers
{
    internal class YLineScaler : IYScalable
    {
        public double ConvertToYCoord(double value, double height, double interval)
        {
            double fraction = 1 - (value / interval);

            return height * fraction;
        }
    }
}
