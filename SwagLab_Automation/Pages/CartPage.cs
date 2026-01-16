using OpenQA.Selenium;

namespace SwagLab_Automation.Pages
{
    public class CartPage
    {
        private IWebDriver driver;
        private By checkoutBtn = By.Id("checkout");

        public CartPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void ProceedToCheckout()
        {
            driver.FindElement(checkoutBtn).Click();
        }

        public bool CanProceedToCheckout()
        {
            return driver.FindElements(checkoutBtn).Count > 0 && driver.FindElement(checkoutBtn).Enabled;
        }
    }
}