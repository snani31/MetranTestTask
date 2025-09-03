namespace MetranTestTaskApplication.DataModel.Testing
{
    internal interface ITestStateObserver
    {
        void UpdateWithResults(ITestResult ob);

        void StatTestingUpdate();

        void CloseTestingUpdate();
    }
}
