using System;
using System.Threading.Tasks;

namespace MetranTestTaskApplication.DataModel.Testing
{
    internal interface ITest
    {
        Task RunAsync();

        ITestResult GetTestResult();

        Func<bool> IsCancelCommandReceived { get; set; }
    }
}
