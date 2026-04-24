using NUnit.Framework;
using test2.Drivers;

namespace test2.Support
{
    public abstract class TestBase
    {
        protected PlaywrightDriver Driver = null!;

        protected async Task InitializeDriverAsync(string? storageStatePath = null)
        {
            Driver = new PlaywrightDriver();
            await Driver.InitializeAsync(storageStatePath);
        }

        [TearDown]
        public void TearDown()
        {
            Driver.Dispose();
        }
    }
}
