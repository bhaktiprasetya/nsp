using Common.STD.Util;
using System;
using System.Diagnostics.CodeAnalysis;
namespace Common.STD.DTO
{
    [SuppressMessage("Microsoft.Design", "CA1053:StaticHolderTypesShouldNotHaveConstructors")]
    public class CSTDSystemConfig
    {
        private static CSTDXMLConfig _systemConfig = null;
        public static String GetValue(String key)
        {
            if (_systemConfig == null)
            {
                try
                {
                    _systemConfig = new CSTDXMLConfig("SystemConfig.xml");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.StackTrace);
                    throw;
                }
            }
            return _systemConfig.Get(key);
        }

        public CSTDSystemConfig()
        {
            if (_systemConfig == null)
            {
                try
                {
                    _systemConfig = new CSTDXMLConfig("SystemConfig.xml");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.StackTrace);
                    throw;
                }
            }
        }
    }
}
