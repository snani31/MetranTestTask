using System;
using System.Threading.Tasks;

namespace MetranTestTaskApplication.DataModel.Testing
{
    internal class Test3 : Test
    {
        const string SQUARE_OUT_OF_RANGE_EXCEPTION_MASSAGE = "Площадь выходит за пределы допустимого диапазона";

        const int MIN_TEST_RUNTIME = 3;

        const int MAX_TEST_RUNTIME = 11;

        const int MAX_ALLOWD_SQUARE = 14000;
        public Test3(string productIdentifier) : base(productIdentifier) { }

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
            int testWidth = new Random().Next(80, 200);
            int testHeight = new Random().Next(50, 150);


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
                if ((testWidth * testHeight) > MAX_ALLOWD_SQUARE)
                {
                    throw new SquareValueIsOutOfRangeException(SQUARE_OUT_OF_RANGE_EXCEPTION_MASSAGE);
                }
                base.TestResult = new Test3Result(base.productIdentifier, this.GetType().Name, testWidth, testHeight);
            }
            catch (Exception ex)
            {
                base.TestResult = new Test3Result(base.productIdentifier, this.GetType().Name, testWidth, testHeight, endsWithError: true, ex);
            }
            finally
            {
                HasResult = true;
            }
        }
    }
}
