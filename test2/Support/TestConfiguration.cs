using Microsoft.Extensions.Configuration;

namespace test2.Support
{
    public class TestSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
        public UserSettings Users { get; set; } = new();
    }

    public class UserSettings
    {
        public UserCredentials StandardUser { get; set; } = new();
        public UserCredentials LockedOutUser { get; set; } = new();
        public UserCredentials InvalidUser { get; set; } = new();
    }

    public class UserCredentials
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public static class TestConfiguration
    {
        private static TestSettings? _settings;

        public static TestSettings Settings => _settings ??= Load();

        private static TestSettings Load()
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            return config.GetSection("TestSettings").Get<TestSettings>()
                ?? throw new InvalidOperationException("Brak sekcji TestSettings w appsettings.json");
        }
    }
}
