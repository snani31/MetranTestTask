using System.Threading;

namespace MetranTestTaskApplication.DataModel.Testing
{
    internal class TestingService : ITestingService, ITestStateObservable
    {
        private readonly ITestResultReportVisitor testResultReportVisitor;

        private ITestStateObserver _testStateObserver;

        private CancellationTokenSource cancelTokenSource;

        private CancellationToken token
        {
            get
            {
                return cancelTokenSource.Token;
            }
        }


        public TestingService(ITestResultReportVisitor testResultReportVisitor, ITestStateObserver observer)
        {
            this.testResultReportVisitor = testResultReportVisitor;

            _testStateObserver = observer;
        }

        public async void RunTestAsync(ITest test)
        {
            cancelTokenSource = new CancellationTokenSource();
            test.IsCancelCommandReceived =
                () =>
                {
                    return token.IsCancellationRequested;
                };
            StartTestingNotify();
            await test.RunAsync();

            ITestResult testResult = test.GetTestResult();

            if (testResult != null)
            {
                HasResultsNotify(testResult);
                testResult?.Accept(testResultReportVisitor);
            }
        }

        public void StopTest()
        {
            cancelTokenSource.Cancel();
            CancelTestingNotify();
        }

        public void StartTestingNotify()
        {
            _testStateObserver.StatTestingUpdate();
        }

        public void CancelTestingNotify()
        {
            _testStateObserver.CloseTestingUpdate();
        }

        public void HasResultsNotify(ITestResult testResult)
        {
            _testStateObserver.UpdateWithResults(testResult);
        }
    }
}
