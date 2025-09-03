using System;
using System.IO;
using System.Windows.Forms;

namespace MetranTestTaskApplication
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string reportsDirrectoryPath = $@"{Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)}\Reports";
            CheckReportsDirrectory(reportsDirrectoryPath);
            Application.Run(new Form1());
        }

        static void CheckReportsDirrectory(string reportsDirrectoryPath)
        {
            if (!Directory.Exists(reportsDirrectoryPath))
            {
                Directory.CreateDirectory(reportsDirrectoryPath);
            }
        }
    }
}
