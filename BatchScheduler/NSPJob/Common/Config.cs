namespace NSPJob.Common
{
    public class Config
    {
        private static Config _appSettings;

        public string AppConnection { get; set; }

        public Config(IConfiguration config)
        {
            // Now set Current
            _appSettings = this;
        }

        public static Config Current
        {
            get
            {
                if (_appSettings == null)
                {
                    _appSettings = GetCurrentSettings();
                }

                return _appSettings;
            }
        }

        public static Config GetCurrentSettings()
        {
            var builder = new ConfigurationBuilder()
                            .SetBasePath(Directory.GetCurrentDirectory())
                            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                            .AddEnvironmentVariables();

            IConfigurationRoot configuration = builder.Build();

            return new Config(configuration);

            //var settings = new Config(configuration.GetSection("AppSettings"));

            //return settings;
        }
    }
}
