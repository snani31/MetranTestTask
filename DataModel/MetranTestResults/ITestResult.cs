
namespace MetranTestTaskApplication.DataModel.Testing
{
    internal interface ITestResult
    {
        void Accept(ITestResultReportVisitor visitor);
    }
}
