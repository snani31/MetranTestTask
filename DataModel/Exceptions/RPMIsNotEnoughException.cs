using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetranTestTaskApplication.DataModel.Testing
{
    internal class RPMIsNotEnoughException : Exception
    {
        public RPMIsNotEnoughException(string message) : base(message) { }
    }
}
