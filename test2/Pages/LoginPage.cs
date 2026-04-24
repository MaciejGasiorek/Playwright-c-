using Microsoft.Playwright;

namespace test2.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;
        private readonly string _baseUrl;

        private const string UsernameInput = "[data-test='username']";
        private const string PasswordInput = "[data-test='password']";
        private const string LoginButton = "[data-test='login-button']";
        private const string ErrorMessage = "[data-test='error']";

        public LoginPage(IPage page, string baseUrl)
        {
            _page = page;
            _baseUrl = baseUrl;
        }

        public async Task NavigateAsync()
        {
            await _page.GotoAsync(_baseUrl);
        }

        public async Task EnterUsernameAsync(string username)
        {
            await _page.FillAsync(UsernameInput, username);
        }

        public async Task EnterPasswordAsync(string password)
        {
            await _page.FillAsync(PasswordInput, password);
        }

        public async Task ClickLoginButtonAsync()
        {
            await _page.ClickAsync(LoginButton);
        }

        public async Task LoginAsync(string username, string password)
        {
            await EnterUsernameAsync(username);
            await EnterPasswordAsync(password);
            await ClickLoginButtonAsync();
        }

        public async Task<string> GetErrorMessageAsync()
        {
            return await _page.TextContentAsync(ErrorMessage) ?? string.Empty;
        }

        public async Task<bool> IsErrorMessageVisibleAsync()
        {
            return await _page.IsVisibleAsync(ErrorMessage);
        }
    }
}
