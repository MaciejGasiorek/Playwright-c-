using NUnit.Framework;
using test2.Drivers;
using test2.Pages;
using test2.Support;

namespace test2
{
    [SetUpFixture]
    public class GlobalSetup
    {
        public static string StorageStatePath { get; } = Path.Combine(Path.GetTempPath(), "auth-state.json");

        [OneTimeSetUp]
        public async Task RunBeforeAllTests()
        {
            var settings = TestConfiguration.Settings;
            var driver = new PlaywrightDriver();
            await driver.InitializeAsync();

            var loginPage = new LoginPage(driver.Page, settings.BaseUrl);
            await loginPage.NavigateAsync();
            await loginPage.LoginAsync(
                settings.Users.StandardUser.Username,
                settings.Users.StandardUser.Password);

            await driver.SaveStorageStateAsync(StorageStatePath);
            driver.Dispose();
        }

        [OneTimeTearDown]
        public void RunAfterAllTests()
        {
            if (File.Exists(StorageStatePath))
                File.Delete(StorageStatePath);
        }
    }
}
