using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SwagLab_Automation.Utilities
{


    public static class ScreenshotHelper
    {
        public static string CaptureScreenshot(IWebDriver driver, string testName)
        {
            ITakesScreenshot ts = (ITakesScreenshot)driver;
            Screenshot screenshot = ts.GetScreenshot();

            string folderPath = Path.Combine(
                Directory.GetCurrentDirectory(), "Reports");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(
                folderPath, $"{testName}_{DateTime.Now:yyyyMMddHHmmss}.png");

            screenshot.SaveAsFile(filePath);

            return filePath; // RETURN path to attach in ExtentReports
        }
    }
}
