using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwagLab_Automation.Pages
{


    public class ProductsPage
    {
        private IWebDriver driver;

        private By addToCartBtn = By.Id("add-to-cart-sauce-labs-backpack");
        private By cartIcon = By.ClassName("shopping_cart_link");

        public ProductsPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void AddProductToCart()
        {
            driver.FindElement(addToCartBtn).Click();
            driver.FindElement(cartIcon).Click();
        }
    }
}
