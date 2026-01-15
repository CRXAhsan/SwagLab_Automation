using Microsoft.VisualStudio.TestTools.UnitTesting;
using SwagLab_Automation.Base;
using SwagLab_Automation.Pages;
using SwagLab_Automation.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
