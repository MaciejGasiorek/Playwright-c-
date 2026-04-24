using Microsoft.Playwright;
using NUnit.Framework;

namespace test2.Pages
{
    public class CheckoutPage
    {
        private readonly IPage _page;
        private readonly string _baseUrl;

        private const string FirstNameInput = "#first-name";
        private const string LastNameInput = "#last-name";
        private const string ZipCodeInput = "[data-test='postalCode']";
        private const string ContinueButton = "[data-test='continue']";
        private const string FinishButton = "[data-test='finish']";
        private const string CompleteMessage = "[data-test='complete-header']";
        private const string ErrorMessage = "[data-test='error']";

        public CheckoutPage(IPage page, string baseUrl)
        {
            _page = page;
            _baseUrl = baseUrl;
        }

        public async Task NavigateToStepOneAsync()
        {
            await _page.GotoAsync($"{_baseUrl}/checkout-step-one.html");
        }

        public async Task FillShippingInfoAsync(string firstName, string lastName, string zip)
        {
            await _page.FillAsync(FirstNameInput, firstName);
            await _page.FillAsync(LastNameInput, lastName);
            await _page.FillAsync(ZipCodeInput, zip);
        }

        public async Task ContinueAsync()
        {
            await _page.ClickAsync(ContinueButton);
        }

        public async Task FinishAsync()
        {
            await _page.ClickAsync(FinishButton);
        }

        public async Task<string> GetCompleteHeaderAsync()
        {
            return await _page.TextContentAsync(CompleteMessage) ?? string.Empty;
        }

        public async Task<string> GetErrorMessageAsync()
        {
            return await _page.TextContentAsync(ErrorMessage) ?? string.Empty;
        }
    }
}
