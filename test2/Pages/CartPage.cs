using Microsoft.Playwright;

namespace test2.Pages
{
    public class CartPage
    {
        private readonly IPage _page;
        private readonly string _baseUrl;

        private const string CartContentsContainer = ".cart_contents_container";
        private const string InventoryItem = "[data-test='inventory-item']";
        private const string InventoryName = ".inventory_item_name";
        private const string CheckoutButton = "[data-test='checkout']";

        private ILocator GetRemoveCartItem(string itemName) =>
            _page
                .GetByRole(AriaRole.Link, new() { Name = itemName })
                .Locator("..") // przejście do cart_item_label
                .GetByRole(AriaRole.Button, new() { Name = "Remove" });

        public CartPage(IPage page, string baseUrl)
        {
            _page = page;
            _baseUrl = baseUrl;
        }

        public async Task NavigateAsync()
        {
            await _page.GotoAsync($"{_baseUrl}/cart.html");
        }

        public async Task<bool> IsDisplayedAsync()
        {
            return await _page.IsVisibleAsync(CartContentsContainer);
        }

        public async Task<int> GetCartItemCountAsync()
        {
            int inventoryCount = await _page.Locator(InventoryItem).CountAsync();
            return inventoryCount;
        }

        public async Task<string> GetCartItemNameAsync()
        {
            return await _page.Locator(InventoryName).InnerTextAsync();
        }

        public async Task RemoveProductFromCartAsync(string InventoryName)
        {
            await GetRemoveCartItem(InventoryName).ClickAsync();
        }

        public async Task ProceedToCheckoutAsync()
        {
            await _page.ClickAsync(CheckoutButton);
        }

    }
}
