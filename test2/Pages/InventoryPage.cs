using Microsoft.Playwright;

namespace test2.Pages
{
    public class InventoryPage
    {
        private readonly IPage _page;
        private readonly string _baseUrl;

        private const string InventoryContainer = ".inventory_container";
        private const string PageTitle = ".title";
        private const string AddToCartButton = ".btn_inventory";
        private const string CartBadge = ".shopping_cart_badge";
        private const string InventoryName = ".inventory_item_name ";

        public InventoryPage(IPage page, string baseUrl)
        {
            _page = page;
            _baseUrl = baseUrl;
        }

        public async Task NavigateAsync()
        {
            await _page.GotoAsync($"{_baseUrl}/inventory.html");
        }

        public async Task<bool> IsDisplayedAsync()
        {
            return await _page.IsVisibleAsync(InventoryContainer);
        }

        public async Task<string> GetTitleAsync()
        {
            return await _page.TextContentAsync(PageTitle) ?? string.Empty;
        }

        public async Task AddProductToCartAsync(int index = 1)
        {
            await _page.Locator(AddToCartButton).Nth(index - 1).ClickAsync();
        }

        public async Task<int> GetCartItemCountAsync()
        {
            var cartBadge = _page.Locator(CartBadge);
            if (!await cartBadge.IsVisibleAsync())
                return 0;

            var countText = await cartBadge.InnerTextAsync();
            return int.Parse(countText);
        }

        public async Task<string> GetInventoryButtonTextAsync(int index = 1)
        {
            return await _page.Locator(AddToCartButton).Nth(index - 1).InnerTextAsync();
        }

        public async Task<string> GetCartItemNameAsync(int index = 1)
        {
            return await _page.Locator(InventoryName).Nth(index - 1).InnerTextAsync();
        }
    }
}
