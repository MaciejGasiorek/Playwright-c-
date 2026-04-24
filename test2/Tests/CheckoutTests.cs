using FluentAssertions;
using NUnit.Framework;
using test2.Pages;
using test2.Support;

namespace test2.Tests
{
    [TestFixture]
    public class CheckoutTests : TestBase
    {
        private InventoryPage _inventoryPage = null!;
        private CartPage _cartPage = null!;
        private CheckoutPage _checkoutPage = null!;

        [SetUp]
        public async Task SetUp()
        {
            var settings = TestConfiguration.Settings;

            await InitializeDriverAsync(GlobalSetup.StorageStatePath);

            _inventoryPage = new InventoryPage(Driver.Page, settings.BaseUrl);
            _cartPage = new CartPage(Driver.Page, settings.BaseUrl);
            _checkoutPage = new CheckoutPage(Driver.Page, settings.BaseUrl);
        }

        [TestCase("John", "Doe", "12345")]
        [TestCase("Anna", "Kowalska", "00001")]
        public async Task CompletedCheckout_ShouldShowConfirmationMessage(string firstName, string lastName, string zip)
        {
            await _inventoryPage.NavigateAsync();

            await _inventoryPage.AddProductToCartAsync(1);

            await _cartPage.NavigateAsync();

            await _cartPage.ProceedToCheckoutAsync();

            await _checkoutPage.FillShippingInfoAsync(firstName, lastName, zip);

            await _checkoutPage.ContinueAsync();

            await _checkoutPage.FinishAsync();

            var message = await _checkoutPage.GetCompleteHeaderAsync();
            message.Should().Be("Thank you for your order!");
        }

        [Test]
        public async Task CheckoutWithMissingFirstName_ShouldShowError()
        {
            await _checkoutPage.NavigateToStepOneAsync();

            await _checkoutPage.FillShippingInfoAsync("", "Doe", "12345");

            await _checkoutPage.ContinueAsync();

            var errorMessage = await _checkoutPage.GetErrorMessageAsync();
            errorMessage.Should().Be("Error: First Name is required");
        }
    }
}
