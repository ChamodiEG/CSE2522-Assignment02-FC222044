using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace STVAssignment.Pages
{
    public class SampleAppPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public SampleAppPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        private By sampleAppLink = By.LinkText("Sample App");
        private By usernameField = By.Name("UserName");
        private By passwordField = By.Name("Password");
        private By loginButton = By.Id("login");
        private By loginStatus = By.Id("loginstatus");

        public void ClickSampleAppLink()
        {
            driver.FindElement(sampleAppLink).Click();
        }

        public bool IsSampleAppPageDisplayed()
        {
            return driver.FindElement(usernameField).Displayed &&
                   driver.FindElement(passwordField).Displayed &&
                   driver.FindElement(loginButton).Displayed;
        }

        public void EnterUsername(string username)
        {
            driver.FindElement(usernameField).Clear();
            driver.FindElement(usernameField).SendKeys(username);
        }

        public void EnterPassword(string password)
        {
            driver.FindElement(passwordField).Clear();
            driver.FindElement(passwordField).SendKeys(password);
        }

        public void ClickLoginButton()
        {
            driver.FindElement(loginButton).Click();
        }

        public string GetLoginStatusMessage()
        {
            return driver.FindElement(loginStatus).Text;
        }

        public void Login(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            ClickLoginButton();
        }
    }
}