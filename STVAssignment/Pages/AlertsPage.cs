using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace STVAssignment.Pages
{
    public class AlertsPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public AlertsPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        private By alertsLink = By.LinkText("Alerts");
        private By alertButton = By.Id("alertButton");
        private By confirmButton = By.Id("confirmButton");
        private By promptButton = By.Id("promptButton");

        public void ClickAlertsLink()
        {
            driver.FindElement(alertsLink).Click();
        }

        public bool IsAlertsPageDisplayed()
        {
            return driver.FindElement(alertButton).Displayed &&
                   driver.FindElement(confirmButton).Displayed &&
                   driver.FindElement(promptButton).Displayed;
        }

        public void ClickAlertButton()
        {
            driver.FindElement(alertButton).Click();
        }

        public void ClickConfirmButton()
        {
            driver.FindElement(confirmButton).Click();
        }

        public void ClickPromptButton()
        {
            driver.FindElement(promptButton).Click();
        }

        public string GetAlertText()
        {
            IAlert alert = driver.SwitchTo().Alert();
            return alert.Text;
        }

        public void AcceptAlert()
        {
            IAlert alert = driver.SwitchTo().Alert();
            alert.Accept();
        }

        public void DismissAlert()
        {
            IAlert alert = driver.SwitchTo().Alert();
            alert.Dismiss();
        }

        public void EnterTextInPromptAndAccept(string text)
        {
            IAlert alert = driver.SwitchTo().Alert();
            alert.SendKeys(text);
            alert.Accept();
        }

        public void EnterTextInPromptAndDismiss(string text)
        {
            IAlert alert = driver.SwitchTo().Alert();
            alert.SendKeys(text);
            alert.Dismiss();
        }
    }
}

