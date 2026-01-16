using Microsoft.VisualStudio.TestTools.UnitTesting;
using SwagLab_Automation.Base;
using SwagLab_Automation.Pages;
using SwagLab_Automation.Utilities;

namespace SwagLab_Automation.Tests
{
    [TestClass]
    public class CheckoutTests : BaseTest
    {
        [TestMethod]
        public void Complete_Checkout()
        {
            new LoginPage(driver).Login(
                ConfigReader.GetTestData("ValidUser", "Username"),
                ConfigReader.GetTestData("ValidUser", "Password"));
            new ProductsPage(driver).AddProductToCart();
            new CartPage(driver).ProceedToCheckout();
            new CheckoutPage(driver).EnterDetails();
            Assert.IsTrue(driver.Url.Contains("checkout"));
        }

        [TestMethod]
        public void Checkout_With_Missing_First_Name()
        {
            new LoginPage(driver).Login(
                ConfigReader.GetTestData("ValidUser", "Username"),
                ConfigReader.GetTestData("ValidUser", "Password"));
            new ProductsPage(driver).AddProductToCart();
            new CartPage(driver).ProceedToCheckout();
            new CheckoutPage(driver).EnterDetails("", "Tariq", "54000");
            Assert.IsTrue(new CheckoutPage(driver).IsErrorDisplayed());
        }

        [TestMethod]
        public void Checkout_With_Missing_Last_Name()
        {
            new LoginPage(driver).Login(
                ConfigReader.GetTestData("ValidUser", "Username"),
                ConfigReader.GetTestData("ValidUser", "Password"));
            new ProductsPage(driver).AddProductToCart();
            new CartPage(driver).ProceedToCheckout();
            new CheckoutPage(driver).EnterDetails("Ahsan", "", "54000");
            Assert.IsTrue(new CheckoutPage(driver).IsErrorDisplayed());
        }

        [TestMethod]
        public void Checkout_With_Missing_Postal_Code()
        {
            new LoginPage(driver).Login(
                ConfigReader.GetTestData("ValidUser", "Username"),
                ConfigReader.GetTestData("ValidUser", "Password"));
            new ProductsPage(driver).AddProductToCart();
            new CartPage(driver).ProceedToCheckout();
            new CheckoutPage(driver).EnterDetails("Ahsan", "Tariq", "");
            Assert.IsTrue(new CheckoutPage(driver).IsErrorDisplayed());
        }

        [TestMethod]
        public void Cancel_Checkout()
        {
            new LoginPage(driver).Login(
                ConfigReader.GetTestData("ValidUser", "Username"),
                ConfigReader.GetTestData("ValidUser", "Password"));
            new ProductsPage(driver).AddProductToCart();
            new CartPage(driver).ProceedToCheckout();
            new CheckoutPage(driver).CancelCheckout();
            Assert.IsTrue(driver.Url.Contains("cart"));
        }
    }
}