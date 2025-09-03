using MetranTestTaskApplication.DataModel.Testing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace MetranTestTaskApplication
{
    public partial class Form1 : Form, ITestStateObserver
    {
        private Dictionary<string,Type> _tests = new Dictionary<string, Type>();
        private ITestingService _testingService;
        private string _reportsDirrectoryPath;

        public Form1()
        {
            _reportsDirrectoryPath = $@"{Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)}\Reports";
            _testingService = new TestingService(new ToFileTestResultReportVisitor(_reportsDirrectoryPath), this);

            InitializeComponent();

            _tests.Add("Тест1", typeof(Test1));
            _tests.Add("Тест2", typeof(Test2));
            _tests.Add("Тест3", typeof(Test3));

            TestsComboboxPreparing(_tests.Keys);

        }

        private void runTestButton_Click(object sender, EventArgs e)
        {
            Type testType = _tests[testsComboBox.Text];

            Test testToRun = (Test)Activator.CreateInstance(testType, identifierEnterTextBox.Text);

            _testingService.RunTestAsync(testToRun);
        }

        private void stopTestButton_Click(object sender, EventArgs e)
        {
            _testingService.StopTest();
        }

        void ITestStateObserver.UpdateWithResults(ITestResult ob)
        {
            if (ob is TestResult ob1 && ob1.endsWithError)
            {
                applicationStateLabel.Text = "Тестирование завершено с ошибкой";
            }
            else
            {
                applicationStateLabel.Text = "Тестирование завершено успешно";
            }
            stopTestButton.Enabled = false;
            runTestButton.Enabled = true;
        }

        public void CloseTestingUpdate()
        {
            stopTestButton.Enabled = false;
            runTestButton.Enabled = true;
            applicationStateLabel.Text = "Тестирование прервано";
        }

        public void StatTestingUpdate()
        {
            runTestButton.Enabled = false;
            stopTestButton.Enabled = true;
            applicationStateLabel.Text = "Идёт тестирование";
        }

        private void TestsComboboxPreparing(IEnumerable<string> itemsStr)
        {
            foreach (string item in itemsStr)
            {
                testsComboBox.Items.Add(item);
            }
            testsComboBox.SelectedIndex = 0;
        }
    }
}
