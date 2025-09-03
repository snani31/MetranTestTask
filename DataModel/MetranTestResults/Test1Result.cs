using System;
namespace MetranTestTaskApplication.DataModel.Testing
{
    internal class Test1Result : TestResult
    {
        public readonly int RPM;


        public Test1Result(string productIdentifier, string testName, int RPM) : base(productIdentifier, testName)
        {
            this.RPM = RPM;
        }

        public Test1Result(string productIdentifier, string testName, int RPM,bool endsWithEror,Exception exception) 
            : base(productIdentifier, testName, endsWithEror,exception) 
        { 
            this.RPM = RPM;
        }
        

        public override void Accept(ITestResultReportVisitor visitor)
        {
            visitor.VisitTest1(this);
        }
    }
}
