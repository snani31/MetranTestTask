using System.IO;

namespace MetranTestTaskApplication.DataModel.Testing
{
    internal class ToFileTestResultReportVisitor : ITestResultReportVisitor
    {
        private readonly string reportsDirrectoryFullPath;
        public ToFileTestResultReportVisitor(string reportsDirrectoryFullPath)
        {
            this.reportsDirrectoryFullPath = reportsDirrectoryFullPath;
        }

        public void VisitTest1(Test1Result test)
        {
            string reportFileFullPath = $@"{reportsDirrectoryFullPath}\{test.productIdentifier}.txt";
            string[] linesToWrite;

            if (test.endsWithError)
            {

                linesToWrite = new string[] {
                    $"Имя теста: {test.testName}"
                    , $"Идентификатор изделия: {test.productIdentifier}"
                    , $"RPM: {test.RPM}"
                    , "Завершился с ошибкой"
                    , $"Имя ошибки: {test.ErrorName}" };

                CreateReportFile(linesToWrite, reportFileFullPath);
            }
            else 
            {
                linesToWrite = new string[] { 
                    $"Имя теста: {test.testName}"
                    ,$"Идентификатор изделия: {test.productIdentifier}"
                    ,$"RPM: {test.RPM}"};

                CreateReportFile(linesToWrite, reportFileFullPath);
            }
        }

        public void VisitTest2(Test2Result test)
        {
            string reportFileFullPath = $@"{reportsDirrectoryFullPath}\{test.productIdentifier}.txt";
            string[] linesToWrite;

            if (test.endsWithError)
            {

                linesToWrite = new string[] {
                    $"Имя теста: {test.testName}"
                    , $"Идентификатор изделия: {test.productIdentifier}"
                    , $"generalHash: {test.generalHashSumm}"
                    , "Завершился с ошибкой"
                    , $"Имя ошибки: {test.ErrorName}" };

                CreateReportFile(linesToWrite, reportFileFullPath);
            }
            else
            {
                linesToWrite = new string[] {
                    $"Имя теста: {test.testName}"
                    , $"Идентификатор изделия: {test.productIdentifier}"
                    , $"generalHash: {test.generalHashSumm}"
                };

                CreateReportFile(linesToWrite, reportFileFullPath);
            }
        }

        public void VisitTest3(Test3Result test)
        {
            string reportFileFullPath = $@"{reportsDirrectoryFullPath}\{test.productIdentifier}.txt";
            string[] linesToWrite;

            if (test.endsWithError)
            {

                linesToWrite = new string[] {
                    $"Имя теста: {test.testName}"
                    , $"Идентификатор изделия: {test.productIdentifier}"
                    , $"Width: {test.width}"
                    , $"Height: {test.height}"
                    , $"Square: {test.height * test.width}"
                    , "Завершился с ошибкой"
                    , $"Имя ошибки: {test.ErrorName}" };

                CreateReportFile(linesToWrite, reportFileFullPath);
            }
            else
            {
                linesToWrite = new string[] {
                    $"Имя теста: {test.testName}"
                    , $"Идентификатор изделия: {test.productIdentifier}"
                    , $"Width: {test.width}"
                    , $"Height: {test.height}"
                    , $"Square: {test.height * test.width}" };

                CreateReportFile(linesToWrite, reportFileFullPath);
            }
        }

        private void CreateReportFile(string[] lines,string filePath)
        {
            using (var fileStream = new FileStream(filePath
                   , FileMode.Create
                   , FileAccess.Write))
            using (var fileWriter = new StreamWriter(fileStream))
            {
                foreach (string line in lines)
                {
                    fileWriter.WriteLine(line);
                }
            }
        }
    }
}
