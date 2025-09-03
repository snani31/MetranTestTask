using System;
namespace MetranTestTaskApplication.DataModel.Testing
{
    internal class Test2Result : TestResult
    {
        public readonly string generalHashSumm;
        public Test2Result(string productIdentifier, string testName, string generalHashSumm) : base(productIdentifier, testName)
        {
            this.generalHashSumm = generalHashSumm;
        }

        public Test2Result(string productIdentifier, string testName, string generalHashSumm, bool endsWithError, Exception exception)
            : base(productIdentifier, testName, endsWithError, exception)
        {
            this.generalHashSumm = generalHashSumm;
        }

        public override void Accept(ITestResultReportVisitor visitor)
        {
            visitor.VisitTest2(this);
        }
    }
}
