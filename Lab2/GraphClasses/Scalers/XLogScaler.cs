using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace GraphClasses.Scalers
{
    internal class XLogScaler : IXScalable
    {
        public double ConvertToXCoord(double value, double width, double interval)
        {
            if (value <= 0)
            {
                return double.NaN;
            }
            
            double logMin = 0;
            double logMax = Math.Log10(interval);

            double logValue = Math.Log10(value);

            double normalized = (logValue - logMin) / (logMax - logMin);

            return width * normalized;
        }
    }
}
