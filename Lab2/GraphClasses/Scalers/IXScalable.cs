using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphClasses.Scalers
{
    internal interface IXScalable
    {
        public double ConvertToXCoord(double value, double width, double interval);
    }
}
