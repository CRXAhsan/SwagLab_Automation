using Microsoft.VisualStudio.TestTools.UnitTesting;
using SwagLab_Automation.Base;
using SwagLab_Automation.Pages;
using SwagLab_Automation.Utilities;

namespace SwagLab_Automation.Tests
{
    [TestClass]
    public class CartTests : BaseTest
    {
        [TestMethod]
        public void Proceed_To_Checkout_From_Cart()
        {
            new LoginPage(driver).Login(
                ConfigReader.GetTestData("ValidUser", "Username"),
                ConfigReader.GetTestData("ValidUser", "Password"));
            new ProductsPage(driver).AddProductToCart();
            new CartPage(driver).ProceedToCheckout();
            Assert.IsTrue(driver.Url.Contains("checkout"));
        }

        [TestMethod]
        public void Cart_Icon_Navigation()
        {
            new LoginPage(driver).Login(
                ConfigReader.GetTestData("ValidUser", "Username"),
                ConfigReader.GetTestData("ValidUser", "Password"));
            var productsPage = new ProductsPage(driver);
            productsPage.GoToCart();
            Assert.IsTrue(driver.Url.Contains("cart"));
        }

        [TestMethod]
        public void Verify_Cart_Badge_Count()
        {
            new LoginPage(driver).Login(
                ConfigReader.GetTestData("ValidUser", "Username"),
                ConfigReader.GetTestData("ValidUser", "Password"));
            var productsPage = new ProductsPage(driver);
            productsPage.AddProductToCart();
            Assert.IsTrue(productsPage.GetCartBadgeCount() == 1);
        }

        [TestMethod]
        public void Empty_Cart_Checkout_Attempt()
        {
            new LoginPage(driver).Login(
                ConfigReader.GetTestData("ValidUser", "Username"),
                ConfigReader.GetTestData("ValidUser", "Password"));
            new ProductsPage(driver).GoToCart();
            var cartPage = new CartPage(driver);
            Assert.IsFalse(cartPage.CanProceedToCheckout());
        }
    }
}