using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetranTestTaskApplication.DataModel.Testing
{
    internal class RPMIsToMatchException: Exception
    {
        public RPMIsToMatchException(string message) : base(message) { }
    }
}
