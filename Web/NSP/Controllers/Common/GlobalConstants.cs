using Toyota.Common.Configuration;
using Toyota.Common.Web.Platform;

namespace NSP.Controllers.Common
{
    internal class GlobalConstants
    {
        private static readonly GlobalConstants instance = new GlobalConstants();

        public static GlobalConstants Instance => instance;

        public string SECURITY_COOKIE_SESSIONID => "_tdk_session_id";

        public string SECURITY_SALT_SESSION_ID
        {
            get
            {
                IConfigurationBinder binder = ApplicationConfigurationCabinet.Instance.GetBinder("Encryption");
                if (binder != null)
                {
                    ConfigurationItem configuration = binder.GetConfiguration("SessionId");
                    if (configuration != null)
                    {
                        return configuration.Value;
                    }
                }

                return "HFz127EDVNL5t9K7";
            }
        }

        public string CONFIGURATION_SINGLE_SIGN_ON_BINDER => "SingleSignOn";

        public string CONFIGURATION_SINGLE_SIGN_ON_URL => "Url";

        public string CONFIGURATION_SYSTEM_NAME => "Application-Name";

        public string CONFIGURATION_SYSTEM_ALIAS => "Application-Alias";

        public RequestParameterConstants RequestParameter { get; private set; }

        public LocationConstants Location { get; private set; }

        public ConfigurationConstants Configuration { get; private set; }

        private GlobalConstants()
        {
            Location = new LocationConstants();
            RequestParameter = new RequestParameterConstants();
            Configuration = new ConfigurationConstants();
        }
    }
}
