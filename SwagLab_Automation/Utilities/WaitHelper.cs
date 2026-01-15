using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwagLab_Automation.Utilities
{


    public class WaitHelper
    {
        public static IWebElement WaitForElementVisible(
            IWebDriver driver, By locator)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            return wait.Until(drv => drv.FindElement(locator));
        }
    }
}
