using Microsoft.VisualStudio.TestTools.UnitTesting;
using SwagLab_Automation.Base;
using SwagLab_Automation.Pages;
using SwagLab_Automation.Utilities;
using System;

namespace SwagLab_Automation.Tests
{
    [TestClass]
    public class LoginTests : BaseTest
    {
        [TestMethod]
        public void Valid_Login_Test()
        {
            var login = new LoginPage(driver);
            login.Login(
                ConfigReader.GetTestData("ValidUser", "Username"),
                ConfigReader.GetTestData("ValidUser", "Password"));
            Assert.IsTrue(driver.Url.Contains("inventory"));
        }

        [TestMethod]
        public void Invalid_Username_Test()
        {
            var login = new LoginPage(driver);
            login.Login("invalidUser", ConfigReader.GetTestData("ValidUser", "Password"));
            Assert.IsTrue(login.IsErrorDisplayed());
        }

        [TestMethod]
        public void Invalid_Password_Test()
        {
            var login = new LoginPage(driver);
            login.Login(ConfigReader.GetTestData("ValidUser", "Username"), "invalidPass");
            Assert.IsTrue(login.IsErrorDisplayed());
        }

        [TestMethod]
        public void Empty_Username_Test()
        {
            var login = new LoginPage(driver);
            login.Login("", ConfigReader.GetTestData("ValidUser", "Password"));
            Assert.IsTrue(login.IsErrorDisplayed());
        }

        [TestMethod]
        public void Empty_Password_Test()
        {
            var login = new LoginPage(driver);
            login.Login(ConfigReader.GetTestData("ValidUser", "Username"), "");
            Assert.IsTrue(login.IsErrorDisplayed());
        }

        [TestMethod]
        public void Locked_Out_User_Test()
        {
            var login = new LoginPage(driver);
            login.Login(
                ConfigReader.GetTestData("LockedOutUser", "Username"),
                ConfigReader.GetTestData("LockedOutUser", "Password"));
            Assert.IsTrue(login.IsErrorDisplayed());
        }

        [TestMethod]
        public void Login_With_Special_Characters()
        {
            var login = new LoginPage(driver);
            login.Login("!@#$%^&*", "!@#$%^&*");
            Assert.IsTrue(login.IsErrorDisplayed());
        }

        [TestMethod]
        public void Login_With_SQL_Injection()
        {
            var login = new LoginPage(driver);
            login.Login("' OR '1'='1", "' OR '1'='1");
            Assert.IsTrue(login.IsErrorDisplayed());
        }

        [TestMethod]
        public void Login_With_Whitespace_Username()
        {
            var login = new LoginPage(driver);
            login.Login("   ", ConfigReader.GetTestData("ValidUser", "Password"));
            Assert.IsTrue(login.IsErrorDisplayed());
        }

        [TestMethod]
        public void Login_With_Whitespace_Password()
        {
            var login = new LoginPage(driver);
            login.Login(ConfigReader.GetTestData("ValidUser", "Username"), "   ");
            Assert.IsTrue(login.IsErrorDisplayed());
        }
    }
}