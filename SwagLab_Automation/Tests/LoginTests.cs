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
    public class LoginTests : BaseTest
    {
        [TestMethod]
        public void Valid_Login_Test()
        {
            LoginPage login = new LoginPage(driver);
            login.Login(
                ConfigReader.GetTestData("ValidUser", "Username"),
                ConfigReader.GetTestData("ValidUser", "Password"));

            Assert.IsTrue(driver.Url.Contains("inventory"));
        }
    }
}
