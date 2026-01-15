using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwagLab_Automation.Pages
{

    public class CheckoutPage
    {
        private IWebDriver driver;

        private By firstName = By.Id("first-name");
        private By lastName = By.Id("last-name");
        private By postalCode = By.Id("postal-code");
        private By continueBtn = By.Id("continue");

        public CheckoutPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void EnterDetails()
        {
            driver.FindElement(firstName).SendKeys("Ahsan");
            driver.FindElement(lastName).SendKeys("Tariq");
            driver.FindElement(postalCode).SendKeys("54000");
            driver.FindElement(continueBtn).Click();
        }
    }
}
