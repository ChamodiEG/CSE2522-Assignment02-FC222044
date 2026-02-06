using NUnit.Framework;
using NUnit.Framework.Legacy;
using STVAssignment.Pages;

namespace STVAssignment.Tests
{
    [TestFixture]
    public class ClientSideDelayTests : BaseTest
    {
        private ClientSideDelayPage clientSideDelayPage;

        [SetUp]
        public void TestSetup()
        {
            base.Setup();
            clientSideDelayPage = new ClientSideDelayPage(driver);
        }

        [Test]
        [Description("TC003_1 - Client Side Delay - Verification of the page")]
        public void TC003_1_ClientSideDelay_VerificationOfThePage()
        {
            clientSideDelayPage.ClickClientSideDelayLink();

            ClassicAssert.IsTrue(clientSideDelayPage.IsClientSideDelayPageDisplayed(),
                "Client Side Delay page should be displayed with trigger button");

            clientSideDelayPage.ClickTriggerButton();
            clientSideDelayPage.WaitForLoadingIndicatorToDisappear();

            ClassicAssert.IsTrue(clientSideDelayPage.IsDataBannerDisplayed(),
                "Data banner should be displayed after loading completes");

            string bannerText = clientSideDelayPage.GetDataBannerText();
            ClassicAssert.IsTrue(bannerText.Contains("Data calculated on the client side"),
                $"Banner should contain 'Data calculated on the client side', but was: {bannerText}");
        }
    }
}