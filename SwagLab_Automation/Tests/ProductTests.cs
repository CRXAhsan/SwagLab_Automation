using Microsoft.VisualStudio.TestTools.UnitTesting;
using SwagLab_Automation.Base;
using SwagLab_Automation.Pages;
using SwagLab_Automation.Utilities;

namespace SwagLab_Automation.Tests
{
    [TestClass]
    public class ProductTests : BaseTest
    {
        [TestMethod]
        public void Add_Product_To_Cart()
        {
            new LoginPage(driver).Login(
                ConfigReader.GetTestData("ValidUser", "Username"),
                ConfigReader.GetTestData("ValidUser", "Password"));
            new ProductsPage(driver).AddProductToCart();
            Assert.IsTrue(driver.Url.Contains("cart"));
        }

        [TestMethod]
        public void Add_Multiple_Products_To_Cart()
        {
            new LoginPage(driver).Login(
                ConfigReader.GetTestData("ValidUser", "Username"),
                ConfigReader.GetTestData("ValidUser", "Password"));
            var productsPage = new ProductsPage(driver);
            productsPage.AddProductToCart();
            productsPage.AddAnotherProductToCart();
            productsPage.GoToCart();
            Assert.IsTrue(productsPage.GetCartItemCount() >= 2);
        }

        [TestMethod]
        public void Remove_Product_From_Cart()
        {
            new LoginPage(driver).Login(
                ConfigReader.GetTestData("ValidUser", "Username"),
                ConfigReader.GetTestData("ValidUser", "Password"));
            var productsPage = new ProductsPage(driver);
            productsPage.AddProductToCart();
            productsPage.GoToCart();
            productsPage.RemoveProductFromCart();
            Assert.IsTrue(productsPage.GetCartItemCount() == 0);
        }

        [TestMethod]
        public void View_Product_Details()
        {
            new LoginPage(driver).Login(
                ConfigReader.GetTestData("ValidUser", "Username"),
                ConfigReader.GetTestData("ValidUser", "Password"));
            var productsPage = new ProductsPage(driver);
            productsPage.ViewProductDetails();
            Assert.IsTrue(driver.Url.Contains("inventory-item"));
        }
    }
}