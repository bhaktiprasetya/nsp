using NPOI.SS.Formula.PTG;
using NSP.Common;
using System;
using System.Collections.Generic;
using Toyota.Common.Credential;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.ReportPainterMaintenance
{
    public class ReportPainterMaintenanceRepository
    {
        #region Singleton
        private static readonly ReportPainterMaintenanceRepository instance = new ReportPainterMaintenanceRepository();
        static ReportPainterMaintenanceRepository()
        {

        }
        private ReportPainterMaintenanceRepository()
        {

        }
        public static ReportPainterMaintenanceRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion

        public ReportPainterMaintenance Search(string id)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            ReportPainterMaintenance Result;
            try
            {
                dynamic args = new
                {
                    Id = id,
                };

                Result = db.SingleOrDefault<ReportPainterMaintenance>("Common/ReportPainterMaintenance/Search", args);
                Result.Param = db.Fetch<ReportPainterVariable>("Common/ReportPainterMaintenance/SearchDetail",args);
                Result.UserList = db.Fetch<string>("Common/ReportPainterMaintenance/SearchUser", args);
            }
            finally
            {
                db.Close();
            }

            return Result;
        }

        public string AddHeader(ReportPainterMaintenance obj)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string Result;
            try
            {
                dynamic args = new
                {
                    obj.REPORT_PAINTER_SYSTEM_ID,
                    obj.REPORT_PAINTER_NM,
                    obj.REPORT_PAINTER_CAT,
                    obj.REPORT_PAINTER_SUB_CAT,
                    obj.TEXT_QUERY,
                    obj.LIMIT_ROW,
                    USERID = obj.CREATED_BY
                };

                Result = db.SingleOrDefault<string>("Common/ReportPainterMaintenance/AddHeader", args);
            }
            finally
            {
                db.Close();
            }

            return Result;
        }
        public void UpdateHeader(ReportPainterMaintenance obj)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                dynamic args = new
                {
                    obj.REPORT_PAINTER_NM,
                    obj.REPORT_PAINTER_ID,
                    obj.TEXT_QUERY,
                    obj.LIMIT_ROW,
                    USERID = obj.CREATED_BY
                };

                db.Execute("Common/ReportPainterMaintenance/UpdateHeader", args);
            }
            finally
            {
                db.Close();
            }

        }

        public void SyncUser(string reportId, string userList, string userId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                dynamic args = new
                {
                    REPORT_PAINTER_ID = reportId
                };

                db.Execute("Common/ReportPainterMaintenance/DeleteUser", args);

                if (!string.IsNullOrEmpty(userList))
                {
                    string[] users = userList.Split(';');
                    foreach (var u in users)
                    {
                        if (string.IsNullOrEmpty(u))
                            continue;

                        args = new
                        {
                            REPORT_PAINTER_ID = reportId,
                            USER_NM = u.Trim(),
                            USERID = userId
                        };

                        db.Execute("Common/ReportPainterMaintenance/AddUser", args);
                    }
                }

            }
            finally
            {
                db.Close();
            }
        }

        public void SyncDetail(string reportId, List<ReportPainterVariable> detailList, string userId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                dynamic args = new
                {
                    REPORT_PAINTER_ID = reportId
                };

                db.Execute("Common/ReportPainterMaintenance/DeleteDetail", args);

                foreach (var d in detailList)
                {
                    if (string.IsNullOrEmpty(d.PARAMETER_NM) || string.IsNullOrEmpty(d.MANDATORY_FLAG) || string.IsNullOrEmpty(d.VARIABLE_NM))
                        continue;

                    args = new
                    {
                        NO = d.NO,
                        REPORT_PAINTER_ID = reportId,
                        PARAMETER_NM = d.PARAMETER_NM,
                        MANDATORY_FLAG = d.MANDATORY_FLAG,
                        VARIABLE_NM = d.VARIABLE_NM,
                        USERID = userId
                    };

                    db.Execute("Common/ReportPainterMaintenance/AddDetail", args);
                }

            }
            finally
            {
                db.Close();
            }
        }

        public string Simulate(string query, string systemId, List<ReportPainterVariable> detailList)
        {
            IDBContext db = DatabaseManager.Instance.GetContext(); // NSP (2)
            if (systemId == "1")
            {
                db = DatabaseManager.Instance.GetContext(Constant.DBContextSurrounding);
            }
            else
                if (systemId == "3") // SPEX
                {
                    db = DatabaseManager.Instance.GetContext(Constant.DBContextSpex);

                }
                else
                    if (systemId == "4") // IPPCS
                    {
                        db = DatabaseManager.Instance.GetContext(Constant.DBContextIppcs);
                    }
                    else
                        if (systemId == "5") // IFAST
                        {
                            db = DatabaseManager.Instance.GetContext(Constant.DBContextIfast);
                        }
                        else
                            if (systemId == "6") // RCS
                            {
                                db = DatabaseManager.Instance.GetContext(Constant.DBContextRCS);
                            }


            try
            {
                foreach (var d in detailList)
                {
                    if (string.IsNullOrEmpty(d.PARAMETER_NM) || string.IsNullOrEmpty(d.MANDATORY_FLAG) || string.IsNullOrEmpty(d.VARIABLE_NM))
                        continue;

                    query = query.Replace(d.VARIABLE_NM, "null");
                }

                var args = new
                {
                    Query = query
                };

                db.Execute("Common/ReportPainterMaintenance/Simulate", args);
                return string.Empty;

            }
            catch(Exception exc)
            {
                return exc.Message;
            }
            finally
            {
                db.Close();
            }
        }


    }
}