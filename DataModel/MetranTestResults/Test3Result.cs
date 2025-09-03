using System;

namespace MetranTestTaskApplication.DataModel.Testing
{
    internal class Test3Result : TestResult
    {
        public readonly int width;

        public readonly int height;

        public Test3Result(string productIdentifier,string testName,int width,int height) : base(productIdentifier, testName) 
        { 
            this.height = height;
            this.width = width;
        }

        public Test3Result(string productIdentifier, string testName, int width, int height,bool endsWithError,Exception exception) 
            : base(productIdentifier, testName,endsWithError,exception)
        {
            this.height = height;
            this.width = width;
        }

        public override void Accept(ITestResultReportVisitor visitor)
        {
            visitor.VisitTest3(this);
        }
    }
}
