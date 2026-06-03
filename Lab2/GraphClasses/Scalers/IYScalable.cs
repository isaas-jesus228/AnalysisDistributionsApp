using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphClasses.Scalers
{
    internal interface IYScalable
    {
        public double ConvertToYCoord(double value, double height, double interval);
    }
}
