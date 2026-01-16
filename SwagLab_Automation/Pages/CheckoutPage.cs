using OpenQA.Selenium;

namespace SwagLab_Automation.Pages
{
    public class CheckoutPage
    {
        private IWebDriver driver;
        private By firstName = By.Id("first-name");
        private By lastName = By.Id("last-name");
        private By postalCode = By.Id("postal-code");
        private By continueBtn = By.Id("continue");
        private By cancelBtn = By.Id("cancel");
        private By errorMessage = By.CssSelector("h3[data-test='error']");

        public CheckoutPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void EnterDetails()
        {
            EnterDetails("Ahsan", "Tariq", "54000");
        }

        public void EnterDetails(string fname, string lname, string pcode)
        {
            driver.FindElement(firstName).Clear();
            driver.FindElement(firstName).SendKeys(fname);
            driver.FindElement(lastName).Clear();
            driver.FindElement(lastName).SendKeys(lname);
            driver.FindElement(postalCode).Clear();
            driver.FindElement(postalCode).SendKeys(pcode);
            driver.FindElement(continueBtn).Click();
        }

        public bool IsErrorDisplayed()
        {
            return driver.FindElements(errorMessage).Count > 0;
        }

        public void CancelCheckout()
        {
            driver.FindElement(cancelBtn).Click();
        }
    }
}