using System;
using System.Threading.Tasks;

namespace MetranTestTaskApplication.DataModel.Testing
{
    internal abstract class Test : ITest
    {
        public readonly string productIdentifier;

        protected bool HasResult { get; set; } = false;

        protected ITestResult TestResult { get; set; } = null;

        public Func<bool> IsCancelCommandReceived { get ; set ; }

        protected Test(string productIdentifier)
        {
            this.productIdentifier = productIdentifier;
        }

        public abstract ITestResult GetTestResult();

        public abstract Task RunAsync();
    }
}
