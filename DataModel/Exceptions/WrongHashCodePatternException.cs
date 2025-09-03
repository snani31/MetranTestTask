using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetranTestTaskApplication.DataModel.Testing
{
    internal class WrongHashCodePatternException: Exception
    {
        public WrongHashCodePatternException(string message) : base(message) { }
    }
}
