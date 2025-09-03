using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetranTestTaskApplication.DataModel.Testing
{
    internal class SquareValueIsOutOfRangeException : Exception
    {
        public SquareValueIsOutOfRangeException(string message) : base(message) { }
    }
}
