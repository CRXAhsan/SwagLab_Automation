using OpenQA.Selenium;

namespace SwagLab_Automation.Pages
{
    public class LoginPage
    {
        private IWebDriver driver;
        private By username = By.Id("user-name");
        private By password = By.Id("password");
        private By loginButton = By.Id("login-button");
        private By errorMessage = By.CssSelector("h3[data-test='error']");

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void Login(string user, string pass)
        {
            driver.FindElement(username).Clear();
            driver.FindElement(username).SendKeys(user);
            driver.FindElement(password).Clear();
            driver.FindElement(password).SendKeys(pass);
            driver.FindElement(loginButton).Click();
        }

        public bool IsErrorDisplayed()
        {
            return driver.FindElements(errorMessage).Count > 0;
        }
    }
}