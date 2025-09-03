using System;
using System.Threading.Tasks;

namespace MetranTestTaskApplication.DataModel.Testing
{
    internal class Test1 : Test
    {
        const string RPM_IS_TO_MUCH_EXCEPTION_MASSAGE = "Слишком много оборотов в минуту";

        const string RPM_IS_NOT_ENOUGH_EXCEPTION_MASSAGE = "Слишком много оборотов в минуту";

        const int MIN_TEST_RUNTIME = 5;

        const int MAX_TEST_RUNTIME = 15;

        const int MIN_ALLOWED_RPM = 100;

        const int MAX_ALLOWED_RPM = 200;
        public Test1(string productIdentifier) : base(productIdentifier) { }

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
            int testRPM = new Random().Next(60, 240);
            int secondsInWork = new Random().Next(MIN_TEST_RUNTIME, MAX_TEST_RUNTIME);

            for (; secondsInWork > 0 ; secondsInWork--)
            {
                await Task.Delay(1000);
                if (IsCancelCommandReceived())
                {
                    return;
                }
            }

            try
            {
                if (testRPM < MIN_ALLOWED_RPM)
                {
                    throw new RPMIsNotEnoughException(RPM_IS_NOT_ENOUGH_EXCEPTION_MASSAGE);
                }
                else if (testRPM > MAX_ALLOWED_RPM)
                {
                    throw new RPMIsToMatchException(RPM_IS_TO_MUCH_EXCEPTION_MASSAGE);
                }
                base.TestResult = new Test1Result(base.productIdentifier, this.GetType().Name, testRPM);
            }
            catch (Exception ex)
            {
                base.TestResult = new Test1Result(base.productIdentifier, this.GetType().Name, testRPM, endsWithEror:true, ex);
            }
            finally
            {
                HasResult = true;
            }
        }
    }
}
