using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
