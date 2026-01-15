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
    }
}
