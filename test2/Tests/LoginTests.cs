using FluentAssertions;
using NUnit.Framework;
using test2.Pages;
using test2.Support;

namespace test2.Tests
{
    [TestFixture]
    public class LoginTests : TestBase
    {
        private LoginPage _loginPage = null!;
        private InventoryPage _inventoryPage = null!;

        [SetUp]
        public async Task SetUp()
        {
            var settings = TestConfiguration.Settings;

            await InitializeDriverAsync();
            _loginPage = new LoginPage(Driver.Page, settings.BaseUrl);
            _inventoryPage = new InventoryPage(Driver.Page, settings.BaseUrl);
            await _loginPage.NavigateAsync();
        }

        [Test]
        public async Task SuccessfulLogin_WithValidCredentials_ShouldShowProductsPage()
        {
            var user = TestConfiguration.Settings.Users.StandardUser;

            await _loginPage.LoginAsync(user.Username, user.Password);

            var isDisplayed = await _inventoryPage.IsDisplayedAsync();
            isDisplayed.Should().BeTrue();

            var title = await _inventoryPage.GetTitleAsync();
            title.Should().Be("Products");
        }

        [Test]
        public async Task Login_WithInvalidCredentials_ShouldShowErrorMessage()
        {
            var user = TestConfiguration.Settings.Users.InvalidUser;

            await _loginPage.LoginAsync(user.Username, user.Password);

            var isVisible = await _loginPage.IsErrorMessageVisibleAsync();
            isVisible.Should().BeTrue();

            var errorMessage = await _loginPage.GetErrorMessageAsync();
            errorMessage.Should().Contain("Username and password do not match any user in this service");
        }

        [Test]
        public async Task Login_WithEmptyCredentials_ShouldShowErrorMessage()
        {
            await _loginPage.LoginAsync("", "");

            var isVisible = await _loginPage.IsErrorMessageVisibleAsync();
            isVisible.Should().BeTrue();

            var errorMessage = await _loginPage.GetErrorMessageAsync();
            errorMessage.Should().Contain("Username is required");
        }
    }
}
