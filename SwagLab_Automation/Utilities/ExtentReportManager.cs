using AventStack.ExtentReports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AventStack.ExtentReports.Reporter;
using System.IO;


namespace SwagLab_Automation.Utilities
{

    public class ExtentReportManager
    {
        public static ExtentReports extent;
        public static ExtentTest test;

        public static void InitReport()
        {
            if (extent == null)
            {
                string reportsFolder = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "Reports");

                if (!Directory.Exists(reportsFolder))
                    Directory.CreateDirectory(reportsFolder);

                string reportPath = Path.Combine(
                    reportsFolder,
                    $"ExtentReport_{DateTime.Now:yyyyMMdd_HHmmss}.html");

                var sparkReporter = new ExtentSparkReporter(reportPath);
                extent = new ExtentReports();
                extent.AttachReporter(sparkReporter);

                extent.AddSystemInfo("Project", "SwagLab Automation");
                extent.AddSystemInfo("Tester", "Ahsan Tariq");
                extent.AddSystemInfo("Framework", "Selenium + MSTest");
            }
        }

        public static void FlushReport()
        {
            extent?.Flush();
        }
    }
}
