using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace NSP.Models.Common
{
    public class SortFilterRepository
    {
        #region Singleton
        private static readonly SortFilterRepository instance = new SortFilterRepository();
        static SortFilterRepository()
        {

        }
        private SortFilterRepository()
        {

        }
        public static SortFilterRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion

        public List<string> GetFilter(string param, int countData)
        {
            int CountValid = 0;
            List<string> result = new List<string>();
            if (!String.IsNullOrEmpty(param))
            {
                string[] SplitParam = param.Split(';');
                if (SplitParam.Length > 0)
                {
                    foreach (var item in SplitParam)
                    {
                        bool IsValid = true;
                        string[] DelimiterParam = item.Split('|');
                        if (IsValid == true)
                        {
                            result.Add(item);
                            CountValid++;
                        }

                    }

                }
            }

            for (int i = 0; i < countData - CountValid; i++)
            {
                result.Add("");
            }

            return result;
        }

        public string ReverseDate(string str,bool isMultiple)
        {

            string Date ="", Day, Month, Year;
            if (isMultiple == true)
            {
                string Date1 = "";
                string Date2 ="";
                string [] ListDate = str.Split('-');
                for (int i = 0; i < 2; i++)
                {
                    Date = ListDate[i].Replace(".", "").Trim();
                    Day = Date.Substring(0, 2);
                    Month = Date.Substring(2, 2);
                    Year = Date.Substring(4, 4);
                    if (i==0)
                    {
                        Date1 = Year + "-" + Month + "-" + Day;
                    }
                    else
                    {
                        Date2 = Year + "-" + Month + "-" + Day;
                        Date = Date1 + ";"+ Date2;
                    }
                    
                }
            }
            else
            {
                Date = str.Replace(".", "");
                Day = Date.Substring(0, 2);
                Month = Date.Substring(2, 2);
                Year = Date.Substring(4, 4);
                Date = Year + "-" + Month + "-" + Day;
            }
            

            return Date;
        }


        public string ConvertDateMultiple (string Date)
        {
            string result = "";
            string format = "dd.MM.yyyy";
            if (Date != null  && Date.Contains("to"))
            {
                Date  = Date.Replace("to", "|");
                string[] DateSplit = Date.Split('|');
                DateTime DateFrom = Convert.ToDateTime(DateSplit[0].Trim());
                string DateFromString = DateFrom.ToString(format);
                string strDateTo = DateSplit[1].Trim();
                DateTime DateTo = Convert.ToDateTime(strDateTo);
                string DateToString = DateTo.ToString(format);
                result = DateFromString + " - " + DateToString;
            }
            return result;

        }

        public bool CheckValidFormat(string DateMultiple)
        {
            bool result = false;
            if (DateMultiple.Contains("to") && DateMultiple.Length == 26)
            {
                string[] SplitDate = DateMultiple.ToLower().Replace("to", ";").Split(';');
                string DateFrom = SplitDate[0].Trim();
                string DateTo = SplitDate[1].Trim();
                var Regex = new Regex(@"^([012]\d|3[01])-(jan|feb|ma[ry]|apr|ju[nl]|aug|sept?|oct|nov|dec)(?:-(\d{4}))?$");
                if (Regex.IsMatch(DateFrom))
                {
                    if (Regex.IsMatch(DateTo))
                    {
                        result = true;
                    }

                }

            }
            return result;
        }

        public string ChangeNull(string Param)
        {
            if (String.IsNullOrEmpty(Param))
            {
                Param = "";
            }
            return Param;
        }




    }
}