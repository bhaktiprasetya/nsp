using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Web;

namespace NSPBatch.Common
{
    public static class Helper
    {
        public static DataTable ToDataTable<T>(this IList<T> data)
        {
            PropertyDescriptorCollection props =
                TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();
            for (int i = 0; i < props.Count; i++)
            {
                PropertyDescriptor prop = props[i];
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }
            object[] values = new object[props.Count];
            foreach (T item in data)
            {
                for (int i = 0; i < values.Length; i++)
                {
                    values[i] = props[i].GetValue(item);
                }
                table.Rows.Add(values);
            }
            return table;
        }

        public static int? getIntValue(string s)
        {
            int t1;
            if (Int32.TryParse(s, out t1))
            {
                return t1;
            }
            return null;
        }

        public static string getStringValue(string s, int maxLength)
        {
            if (s.Length > maxLength)
            {
                return s.Substring(0, maxLength);
            }
            return s;
        }

        public static DateTime? getDateTimeValue(string s)
        {
            DateTime o;
            if (DateTime.TryParseExact(s, "yyyyMMdd", CultureInfo.CurrentCulture, DateTimeStyles.None, out o)) return o;
            return DateTime.TryParse(s, out o) ? o : (DateTime?)null;
        }

        public static string Stringify(object obj)
        {
            if (obj == null)
                return "null";

            Type type = obj.GetType();
            PropertyInfo[] properties = type.GetProperties();

            StringBuilder sb = new StringBuilder();
            int i = 0;
            foreach (PropertyInfo property in properties)
            {
                object value = null;
                try
                {
                    value = property.GetValue(obj, null);
                } catch (Exception ex) {
                    value = "?";
                }
                if (i++ > 0)
                {
                    sb.Append(", ");
                }
                sb.Append(property.Name);
                sb.Append(": "); 
                sb.Append(Convert.ToString(value));                
            }
            return sb.ToString();
        }

        public static string Error(this Exception ex, string fun, object param = null)
        {
            StringBuilder b = new StringBuilder("");

            b.Append($"{fun}\t");

            string st = null;

            int i = 0;
            while (ex != null && (i++ < 7))
            {
                b.Append($"\t[{ex.GetType().Name}] {ex.Message}");
                if (st == null) st = ex.StackTrace;

                ex = ex.InnerException;
                b.AppendLine("");
            }
            if (param != null)
            {
                string paramstr = Stringify(param);
                b.AppendLine($"\t{paramstr}\r\n");                
            }
            return b.ToString();            
        }
    }
}
