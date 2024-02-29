using System;
using System.Collections.Generic;
using System.Linq;
using NSP.Common;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Common
{
    public class SystemMasterRepository
    {
        #region Singleton
        private static readonly SystemMasterRepository instance = new SystemMasterRepository();
        static SystemMasterRepository()
        {

        }
        private SystemMasterRepository()
        {

        }
        public static SystemMasterRepository Instance
        {
            get
            {
                return instance;
            }
        }

        #endregion

        public SystemMaster Search(string SystemType, string SystemCd)
        {
            IEnumerable<SystemMaster> SystemMasters = null;
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                SystemMasters = db.Fetch<SystemMaster>("Common/SystemMaster/Search", new { SYSTEM_TYPE = SystemType, SYSTEM_CD = SystemCd });
            }
            catch (Exception)
            {
            }
            db.Close();

            return SystemMasters.FirstOrDefault();
        }

        public List<String> SearchSystemCode(string SystemType)
        {
            IEnumerable<String> SystemMasters = null;
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                SystemMasters = db.Fetch<String>("Common/SystemMaster/SearchSystemCode", new { SYSTEM_TYPE = SystemType });
            }
            catch (Exception)
            {
            }
            db.Close();

            return SystemMasters.ToList();
        }

        public IList<SystemMaster> SearchSystemTypeAndCode(string SystemType, string SystemCode)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<SystemMaster> Result;
            try
            {
                dynamic args = new
                {
                    SYSTEM_TYPE = SystemType,
                    SYSTEM_CD = SystemCode
                };

                Result = db.Fetch<SystemMaster>("Common/SystemMaster/SearchSystemTypeAndCode", args);
            }
            finally
            {
                db.Close();
            }

            return Result;
        }

        public string CheckSpecialCharacter(string Parameter, string ParameterValue)
        {
            string Result = "";
            if (!String.IsNullOrEmpty(ParameterValue))
            {
                string SpecialCharacter = Constant.SpecialChar;
                foreach (char c in SpecialCharacter)
                {
                    if (ParameterValue.Contains(c.ToString()))
                    {
                        Parameter = Parameter + "(" + ParameterValue + ")";
                        Result = MessageRepository.Instance.getTextMessage("MVISSTD045E", Parameter, c.ToString());
                        break;
                    }
                }
            }
            
            return Result;
        }
    }
}