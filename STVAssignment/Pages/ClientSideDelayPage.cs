using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace STVAssignment.Pages
{
    public class ClientSideDelayPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public ClientSideDelayPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        }

        private By clientSideDelayLink = By.LinkText("Client Side Delay");
        private By triggerButton = By.Id("ajaxButton");
        private By loadingIndicator = By.CssSelector("#spinner");
        private By dataBanner = By.CssSelector(".bg-success");

        public void ClickClientSideDelayLink()
        {
            driver.FindElement(clientSideDelayLink).Click();
        }

        public bool IsClientSideDelayPageDisplayed()
        {
            return driver.FindElement(triggerButton).Displayed;
        }

        public void ClickTriggerButton()
        {
            driver.FindElement(triggerButton).Click();
        }

        public bool IsLoadingIndicatorVisible()
        {
            try
            {
                return driver.FindElement(loadingIndicator).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public void WaitForLoadingIndicatorToDisappear()
        {
            wait.Until(d => IsLoadingIndicatorVisible());
            wait.Until(d => !IsLoadingIndicatorVisible());
        }

        public bool IsDataBannerDisplayed()
        {
            return driver.FindElement(dataBanner).Displayed;
        }

        public string GetDataBannerText()
        {
            return driver.FindElement(dataBanner).Text;
        }
    }
}