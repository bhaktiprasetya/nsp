using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using Toyota.Common.Download;

namespace NSP.Common.Helpers
{
    public static class DownloadConfigHelper
    {
        public static DownloadConfig AsDownloadConfig(this Type type, int StartRow = 1)
        {
            DownloadConfig d = new DownloadConfig();

            var nodesc = type.GetProperties()
                .Where(prop => !Attribute.IsDefined(prop, typeof(DescriptionAttribute)));
            int i = 0;
            foreach (var prop in nodesc)
            {
                var dna = prop.GetCustomAttributes(typeof(DisplayNameAttribute), false).FirstOrDefault();
                if (dna != null)
                {
                    string nm = ((DisplayNameAttribute)dna).DisplayName;
                    d.Detail.Add(new DetailConfig() { ColumnNo = ++i, ColumnDbField = prop.Name, ColumnHeader = nm });
                    Debug.WriteLine($"{i:000} {prop.Name} [{nm}]");
                }

            }
            d.Header.StartRow = StartRow;
            return d;
        }
    }
}