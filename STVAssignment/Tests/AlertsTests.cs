using NUnit.Framework;
using NUnit.Framework.Legacy;
using STVAssignment.Pages;
using System.Threading;

namespace STVAssignment.Tests
{
    [TestFixture]
    public class AlertsTests : BaseTest
    {
        private AlertsPage alertsPage;

        [SetUp]
        public void TestSetup()
        {
            base.Setup();
            alertsPage = new AlertsPage(driver);
        }

        [Test]
        [Description("TC004_1 - Alerts - Verification of the Alerts page")]
        public void TC004_1_Alerts_VerificationOfTheAlertsPage()
        {
            alertsPage.ClickAlertsLink();

            ClassicAssert.IsTrue(alertsPage.IsAlertsPageDisplayed(),
                "Alerts page should be displayed with Alert, Confirm, and Prompt buttons");
        }

        [Test]
        [Description("TC004_2 - Alerts - Verification of the Alert text")]
        public void TC004_2_Alerts_VerificationOfTheAlertText()
        {
            alertsPage.ClickAlertsLink();
            alertsPage.ClickAlertButton();

            Thread.Sleep(1000); // Wait for alert to appear

            string alertText = alertsPage.GetAlertText();
            ClassicAssert.IsTrue(alertText.Contains("Today is a working day") ||
                                alertText.Contains("less likely a holiday"),
                $"Alert should contain expected text, but was: {alertText}");

            alertsPage.AcceptAlert();
        }

        [Test]
        [Description("TC004_3 - Alerts - Verification of the Alert text depending on the first alert")]
        public void TC004_3_Alerts_VerificationOfTheAlertTextDependingOnFirstAlert()
        {
            alertsPage.ClickAlertsLink();
            alertsPage.ClickConfirmButton();

            Thread.Sleep(1000);

            string firstAlertText = alertsPage.GetAlertText();
            ClassicAssert.IsTrue(firstAlertText.Contains("Friday") && firstAlertText.ToLower().Contains("agree"),
                $"First confirm alert should ask about Friday, but was: {firstAlertText}");

            alertsPage.AcceptAlert();

            Thread.Sleep(1000);

            string secondAlertText = alertsPage.GetAlertText();
            ClassicAssert.AreEqual("Yes", secondAlertText,
                $"Second alert should show 'Yes', but was: {secondAlertText}");

            alertsPage.AcceptAlert();
            Thread.Sleep(1000);

            alertsPage.ClickConfirmButton();
            Thread.Sleep(1000);

            alertsPage.DismissAlert();
            Thread.Sleep(1000);

            string thirdAlertText = alertsPage.GetAlertText();
            ClassicAssert.AreEqual("No", thirdAlertText,
                $"Third alert should show 'No', but was: {thirdAlertText}");

            alertsPage.AcceptAlert();
        }

        [Test]
        [Description("TC004_4 - Alerts - Verification of the Alert prompt")]
        public void TC004_4_Alerts_VerificationOfTheAlertPrompt()
        {
            alertsPage.ClickAlertsLink();
            alertsPage.ClickPromptButton();
            Thread.Sleep(1000);

            string randomText = "TestInput123";
            alertsPage.EnterTextInPromptAndAccept(randomText);

            Thread.Sleep(1000);

            string resultAlertText = alertsPage.GetAlertText();
            ClassicAssert.IsTrue(resultAlertText.Contains("User value:") && resultAlertText.Contains(randomText),
                $"Alert should contain 'user value {randomText}', but was: {resultAlertText}");

            alertsPage.AcceptAlert();
            Thread.Sleep(1000);

            alertsPage.ClickPromptButton();
            Thread.Sleep(1000);

            alertsPage.EnterTextInPromptAndDismiss("AnyText");
            Thread.Sleep(1000);

            string dismissResultText = alertsPage.GetAlertText();
            ClassicAssert.IsTrue(dismissResultText.Contains("User value:") && dismissResultText.Contains("no answer"),
                $"Alert should contain 'user value - No answer', but was: {dismissResultText}");

            alertsPage.AcceptAlert();
        }
    }
}