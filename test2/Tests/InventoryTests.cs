using FluentAssertions;
using NUnit.Framework;
using test2.Pages;
using test2.Support;

namespace test2.Tests
{
    [TestFixture]
    public class InventoryTests : TestBase
    {
        private InventoryPage _inventoryPage = null!;

        [SetUp]
        public async Task SetUp()
        {
            var settings = TestConfiguration.Settings;

            await InitializeDriverAsync(GlobalSetup.StorageStatePath);
            _inventoryPage = new InventoryPage(Driver.Page, settings.BaseUrl);
            await _inventoryPage.NavigateAsync();
        }

        [Test]
        public async Task AddOneProductToCart()
        {
            const int productIndex = 2;

            await _inventoryPage.AddProductToCartAsync(productIndex);

            var cartCount = await _inventoryPage.GetCartItemCountAsync();
            cartCount.Should().Be(1);

            var buttonText = await _inventoryPage.GetInventoryButtonTextAsync(productIndex);
            buttonText.Should().Be("Remove");
        }
    }
}
