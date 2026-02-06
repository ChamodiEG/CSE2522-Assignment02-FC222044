using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace STVAssignment.Pages
{
    public class TextInputPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public TextInputPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        private By textInputLink = By.LinkText("Text Input");
        private By inputField = By.Id("newButtonName");
        private By updateButton = By.Id("updatingButton");

        public void ClickTextInputLink()
        {
            driver.FindElement(textInputLink).Click();
        }

        public bool IsTextInputPageDisplayed()
        {
            return driver.FindElement(inputField).Displayed &&
                   driver.FindElement(updateButton).Displayed;
        }

        public void EnterTextIntoInputField(string text)
        {
            driver.FindElement(inputField).Clear();
            driver.FindElement(inputField).SendKeys(text);
        }

        public void ClickUpdateButton()
        {
            driver.FindElement(updateButton).Click();
        }

        public string GetButtonText()
        {
            return driver.FindElement(updateButton).Text;
        }
    }
}

