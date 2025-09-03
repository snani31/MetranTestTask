
namespace MetranTestTaskApplication.DataModel.Testing
{
    internal interface ITestResultReportVisitor
    {
        void VisitTest1(Test1Result test);
        void VisitTest2(Test2Result test);
        void VisitTest3(Test3Result test);
    }
}
