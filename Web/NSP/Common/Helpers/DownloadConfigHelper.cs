using NPOI.SS.UserModel;
using System;
using System.ComponentModel;
using System.Linq;
using System.Text;
using Toyota.Common.Download;
using System.Web.Mvc;
using System.IO;

namespace NSP.Common.Helpers
{
    public static class DownloadConfigHelper
    {
        public static DownloadConfig AsDownloadConfig(this Type type, int StartRow=1)
        {
            DownloadConfig d = new DownloadConfig(); 

            var nodesc = type.GetProperties()
                .Where(prop => !Attribute.IsDefined(prop, typeof(DescriptionAttribute)));
            int i = 0;
            foreach (var prop in nodesc)
            {
                var dna = prop.GetCustomAttributes(typeof(DisplayNameAttribute), false).FirstOrDefault();
                var nm = dna != null ? ((DisplayNameAttribute)dna).DisplayName : prop.Name;
                d.Detail.Add(new DetailConfig() { ColumnNo = ++i, ColumnDbField = prop.Name, ColumnHeader = nm });

                Console.WriteLine($"Member: {prop.Name}, DisplayName: {nm}");
            }
            d.Header.StartRow = StartRow;
            return d;
        }
    }
}