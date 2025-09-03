using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MetranTestTaskApplication.DataModel.Testing
{
    internal class Test2 : Test
    {
        const string WRONG_HASHCODE_PATTERN_EXCEPTION_MASSAGE = "Слишком много оборотов в минуту";

        const int MIN_TEST_RUNTIME = 7;

        const int MAX_TEST_RUNTIME = 12;

        const string NOT_ALLOWED_HASH_REGEX_PATTERN = @"\d*[1-6]{3}\d*";

        public Test2(string productIdentifier) : base(productIdentifier) { }

        public override ITestResult GetTestResult()
        {
            if (HasResult)
            {
                return base.TestResult;
            }

            return null;
        }

        public async override Task RunAsync()
        {
            string generalHashSumm = Guid.NewGuid().ToString();
            int secondsInWork = new Random().Next(MIN_TEST_RUNTIME, MAX_TEST_RUNTIME);

            for (; secondsInWork > 0; secondsInWork--)
            {
                await Task.Delay(1000);
                if (IsCancelCommandReceived())
                {
                    return;
                }
            }

            try
            {
                if (Regex.IsMatch(generalHashSumm, NOT_ALLOWED_HASH_REGEX_PATTERN))
                {
                    throw new WrongHashCodePatternException(WRONG_HASHCODE_PATTERN_EXCEPTION_MASSAGE);
                }
               base.TestResult = new Test2Result(base.productIdentifier, this.GetType().Name, generalHashSumm);
            }
            catch (Exception ex)
            {
                base.TestResult = new Test2Result(base.productIdentifier, this.GetType().Name, generalHashSumm, endsWithError: true, ex);
            }
            finally
            {
                HasResult = true;
            }
        }
    }
}
