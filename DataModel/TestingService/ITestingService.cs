namespace MetranTestTaskApplication.DataModel.Testing
{
    internal interface ITestingService
    {
        void RunTestAsync(ITest test);

        void StopTest();
    }
}
