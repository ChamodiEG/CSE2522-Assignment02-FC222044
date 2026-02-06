using NUnit.Framework;
using NUnit.Framework.Legacy;
using NUnit.Framework.Interfaces;
using STVAssignment.Pages;

namespace STVAssignment.Tests
{
    [TestFixture]
    public class TextInputTests : BaseTest
    {
        private TextInputPage textInputPage;

        [SetUp]
        public void TestSetup()
        {
            base.Setup();
            textInputPage = new TextInputPage(driver);
        }

        [Test]
        [Description("TC001_1 - Text Input - Verification of the page")] //Used description attribute instead of testname attribute because when i try to use it, an error msg is shown as it was removed in a later version of NUnit
        public void TC001_1_TextInput_VerificationOfThePage()
        {

            textInputPage.ClickTextInputLink();

            ClassicAssert.IsTrue(textInputPage.IsTextInputPageDisplayed(),
                "Text Input page should be displayed with input field and button");

            string randomText = "MyNewButton";
            textInputPage.EnterTextIntoInputField(randomText);
            textInputPage.ClickUpdateButton();

            string actualButtonText = textInputPage.GetButtonText();
            ClassicAssert.AreEqual(randomText, actualButtonText,
                $"Button text should be '{randomText}' but was '{actualButtonText}'");
        }
    }
}