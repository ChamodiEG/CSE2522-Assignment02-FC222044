using NUnit.Framework;
using NUnit.Framework.Legacy;
using STVAssignment.Pages;

namespace STVAssignment.Tests
{
    [TestFixture]
    public class SampleAppTests : BaseTest
    {
        private SampleAppPage sampleAppPage;

        [SetUp]
        public void TestSetup()
        {
            base.Setup();
            sampleAppPage = new SampleAppPage(driver);
        }

        [Test]
        [Description("TC002_1 - Sample App - Verification of the page")]
        public void TC002_1_SampleApp_VerificationOfThePage()
        {
            sampleAppPage.ClickSampleAppLink();

            ClassicAssert.IsTrue(sampleAppPage.IsSampleAppPageDisplayed(),
                "Sample App page should display username field, password field, and login button");
        }

        [Test]
        [Description("TC002_2 - Sample App - Verification of a successful login")]
        public void TC002_2_SampleApp_VerificationOfSuccessfulLogin()
        {
            sampleAppPage.ClickSampleAppLink();

            string username = "TestUser";
            string password = "pwd";
            sampleAppPage.Login(username, password);

            string loginMessage = sampleAppPage.GetLoginStatusMessage();
            ClassicAssert.IsTrue(loginMessage.Contains("Welcome"),
                $"Login status should contain 'Welcome', but was: {loginMessage}");
            ClassicAssert.IsTrue(loginMessage.Contains(username),
                $"Login status should contain username '{username}', but was: {loginMessage}");
        }

        [Test]
        [Description("TC002_3 - Sample App - Verification of an unsuccessful login")]
        public void TC002_3_SampleApp_VerificationOfUnsuccessfulLogin()
        {
            sampleAppPage.ClickSampleAppLink();

            string username = "TestUser";
            string incorrectPassword = "wrongpassword";
            sampleAppPage.Login(username, incorrectPassword);

            string loginMessage = sampleAppPage.GetLoginStatusMessage();
            ClassicAssert.IsTrue(loginMessage.Contains("Invalid username/password"),
                $"Login status should contain 'Invalid username/password', but was: {loginMessage}");
        }
    }
}