using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using SwagLab_Automation.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwagLab_Automation.Base
{

    [TestClass]
    public class BaseTest
    {
        protected IWebDriver driver;

        [TestInitialize]
        public void SetUp()
        {
            // Initialize ExtentReports
            ExtentReportManager.InitReport();

            // Create a test node for the current test
            ExtentReportManager.test = ExtentReportManager.extent.CreateTest(TestContext.TestName);

            driver = DriverFactory.InitDriver();
            driver.Navigate().GoToUrl(ConfigReader.AppUrl);
        }

        [TestCleanup]
        public void TearDown()
        {
            string screenshotPath = ScreenshotHelper.CaptureScreenshot(driver, TestContext.TestName);

            // Attach screenshot to report
            if (TestContext.CurrentTestOutcome == UnitTestOutcome.Failed)
            {
                ExtentReportManager.test.Fail("Test Failed")
                    .AddScreenCaptureFromPath(screenshotPath);
            }
            else
            {
                ExtentReportManager.test.Pass("Test Passed")
                    .AddScreenCaptureFromPath(screenshotPath);
            }

            driver.Quit();

            // Flush the report once after each test
            ExtentReportManager.FlushReport();
        }


        public TestContext TestContext { get; set; }
    }
}
