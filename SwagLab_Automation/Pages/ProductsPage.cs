using OpenQA.Selenium;

namespace SwagLab_Automation.Pages
{
    public class ProductsPage
    {
        private IWebDriver driver;
        private By addToCartBtn = By.Id("add-to-cart-sauce-labs-backpack");
        private By addToCartBtn2 = By.Id("add-to-cart-sauce-labs-bike-light");
        private By cartIcon = By.ClassName("shopping_cart_link");
        private By cartBadge = By.ClassName("shopping_cart_badge");
        private By removeBtn = By.Id("remove-sauce-labs-backpack");
        private By productLink = By.CssSelector("a[id^='item_']");

        public ProductsPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void AddProductToCart()
        {
            driver.FindElement(addToCartBtn).Click();
            driver.FindElement(cartIcon).Click();
        }

        public void AddAnotherProductToCart()
        {
            driver.FindElement(addToCartBtn2).Click();
        }

        public void GoToCart()
        {
            driver.FindElement(cartIcon).Click();
        }

        public int GetCartItemCount()
        {
            var items = driver.FindElements(By.ClassName("cart_item"));
            return items.Count;
        }

        public int GetCartBadgeCount()
        {
            var badges = driver.FindElements(cartBadge);
            return badges.Count > 0 ? int.Parse(badges[0].Text) : 0;
        }

        public void RemoveProductFromCart()
        {
            driver.FindElement(removeBtn).Click();
        }

        public void ViewProductDetails()
        {
            driver.FindElement(productLink).Click();
        }
    }
}