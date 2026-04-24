using Microsoft.Playwright;

namespace test2.Drivers
{
    public class PlaywrightDriver : IDisposable
    {
        private IPlaywright? _playwright;
        private IBrowser? _browser;
        private IBrowserContext? _context;
        private IPage? _page;

        public IPage Page => _page ?? throw new InvalidOperationException("Page not initialized. Call InitializeAsync first.");

        public async Task InitializeAsync(string? storageStatePath = null)
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
                Args = new List<string> { "--start-maximized" },
                SlowMo = 50,
                Channel = "chrome"
            });
            _context = await _browser.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = ViewportSize.NoViewport,
                StorageStatePath = storageStatePath
            });
            _page = await _context.NewPageAsync();
        }

        public async Task SaveStorageStateAsync(string path)
        {
            if (_context == null) throw new InvalidOperationException("Context not initialized.");
            await _context.StorageStateAsync(new BrowserContextStorageStateOptions { Path = path });
        }

        public void Dispose()
        {
            _context?.DisposeAsync().GetAwaiter().GetResult();
            _browser?.DisposeAsync().GetAwaiter().GetResult();
            _playwright?.Dispose();
        }
    }
}
