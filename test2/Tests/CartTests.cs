using FluentAssertions;
using NUnit.Framework;
using test2.Pages;
using test2.Support;

namespace test2.Tests
{
    [TestFixture]
    public class CartTests : TestBase
    {
        private InventoryPage _inventoryPage = null!;
        private CartPage _cartPage = null!;

        [SetUp]
        public async Task SetUp()
        {
            var settings = TestConfiguration.Settings;

            await InitializeDriverAsync(GlobalSetup.StorageStatePath);

            _inventoryPage = new InventoryPage(Driver.Page, settings.BaseUrl);
            _cartPage = new CartPage(Driver.Page, settings.BaseUrl);

            await _inventoryPage.NavigateAsync();

            await _inventoryPage.AddProductToCartAsync(1);
        }

        [Test]
        public async Task AddedProduct_ShouldAppearInCart()
        {
            await _cartPage.NavigateAsync();

            var cartItemName = await _cartPage.GetCartItemNameAsync();
            var inventoryItemName = await _inventoryPage.GetCartItemNameAsync(1);

            cartItemName.Should().Be(inventoryItemName);
        }

        [Test]
        public async Task RemovedProduct_ShouldDisappearFromCart()
        {
            await _cartPage.NavigateAsync();

            var isDisplayed = await _cartPage.IsDisplayedAsync();
            isDisplayed.Should().BeTrue();

            var cartItemCount = await _cartPage.GetCartItemCountAsync();
            cartItemCount.Should().Be(1);

            var cartItemName = await _cartPage.GetCartItemNameAsync();
            await _cartPage.RemoveProductFromCartAsync(cartItemName);
            var updatedCartItemCount = await _cartPage.GetCartItemCountAsync();
            updatedCartItemCount.Should().Be(0);
        }

    }
}
