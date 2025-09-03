using System;

namespace MetranTestTaskApplication.DataModel.Testing
{
    internal abstract class TestResult : ITestResult
    {
        public readonly string productIdentifier;

        public readonly string testName;

        private readonly Exception exception;

        public readonly bool endsWithError;

        public string ErrorName { get
            {
                return exception?.GetType().Name ?? String.Empty;
            } }

        protected TestResult(string productIdentifier,string testName)
        {
            this.productIdentifier = productIdentifier;
            this.testName = testName;
        }

        protected TestResult(string productIdentifier, string testName, bool endsWithError ,Exception exception) : this (productIdentifier, testName)
        {
            this.exception = exception;
            this.endsWithError = endsWithError;
        }

        public abstract void Accept(ITestResultReportVisitor visitor);
    }
}
