namespace MetranTestTaskApplication.DataModel.Testing
{
    internal interface ITestStateObservable
    {
        void StartTestingNotify();
        void CancelTestingNotify();
        void HasResultsNotify(ITestResult testResult);
    }
}
