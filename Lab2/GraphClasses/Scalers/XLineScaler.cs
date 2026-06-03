using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace GraphClasses.Scalers
{
    internal class XLineScaler : IXScalable
    {
        public double ConvertToXCoord(double value, double width, double interval)
        {
            double fraction = value / interval;

            return width * fraction;
        }
    }
}
