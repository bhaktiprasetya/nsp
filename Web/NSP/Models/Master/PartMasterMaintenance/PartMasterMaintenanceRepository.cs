using NSP.Models.ASN.DeliveryNoteASNInquiry;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Toyota.Common.Credential;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Master.PartMasterMaintenance
{
    public class PartMasterMaintenanceRepository
    {
        #region Singleton
        private static readonly PartMasterMaintenanceRepository instance = new PartMasterMaintenanceRepository();
        static PartMasterMaintenanceRepository()
        {

        }
        private PartMasterMaintenanceRepository()
        {

        }
        public static PartMasterMaintenanceRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion


        public IList<PartMasterMaintenanceUpload> SearchUpload(PartMasterMaintenanceSearch param, long rowStart, long rowEnd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<PartMasterMaintenanceUpload> Result;
            try
            {

                dynamic args = new
                {
                    RowStart = rowStart,
                    RowEnd = rowEnd,
                };

                Result = db.Fetch<PartMasterMaintenanceUpload>("Master/PartMasterMaintenance/UploadSearch", args);

                //return new List<PartMasterMaintenance>();
            }
            finally
            {
                db.Close();
            }
            return Result;

        }
        public IList<PartMasterMaintenance> Search(PartMasterMaintenanceSearch param, long rowStart, long rowEnd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<PartMasterMaintenance> Result;
            try
            {
                string GT_SUPPLIER_CD = "";
                string GT_SUPPLIER_PLANT_CD = "";
                string SUPPLIER_CD = "";
                string SUPPLIER_PLANT_CD = "";
                string SUB_SUPPLIER_CD = "";
                string SUB_SUPPLIER_PLANT_CD = "";

                if(param.GT_SUPPLIER_CD != null && param.GT_SUPPLIER_CD != "")
                {
                    GT_SUPPLIER_CD = param.GT_SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                    GT_SUPPLIER_PLANT_CD = param.GT_SUPPLIER_CD.Substring(5).Replace("-", "");
                }

                if (param.SUPPLIER_CD != null && param.SUPPLIER_CD != "")
                {
                    SUPPLIER_CD = param.SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                    SUPPLIER_PLANT_CD = param.SUPPLIER_CD.Substring(5).Replace("-", "");
                }

                if (param.SUB_SUPPLIER_CD != null && param.SUB_SUPPLIER_CD != "")
                {
                    SUB_SUPPLIER_CD = param.SUB_SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                    SUB_SUPPLIER_PLANT_CD = param.SUB_SUPPLIER_CD.Substring(5).Replace("-", "");
                }
                


                dynamic args = new
                {
                    RowStart = rowStart,
                    RowEnd = rowEnd,
                    CHANGED_DT_FROM = param.CHANGED_DT_FR,
                    CHANGED_DT_TO = param.CHANGED_DT_TO,
                    VALID_DT_FROM = param.VALID_FROM_FR,
                    VALID_DT_TO = param.VALID_FROM_TO,
                    PALLETIZE_CD = param.PALLETIZE_CD,
                    MAINTAIN_STS = param.MAINTAIN_STS,
                    LOCATION_GRP_CD = "%" + param.LOCATION_GROUP_CD + "%",
                    PART_NAME = "%" + param.PART_NAME + "%",
                    PART_NO = "%" + param.PART_NO + "%",
                    SUPPLIER_CD = SUPPLIER_CD,
                    SUPPLIER_PLANT_CD = SUPPLIER_PLANT_CD,
                    SUB_SUPPLIER_CD = SUB_SUPPLIER_CD,
                    SUB_SUPPLIER_PLANT_CD = SUB_SUPPLIER_PLANT_CD,
                    GT_SUPPLIER_CD = GT_SUPPLIER_CD,
                    GT_SUPPLIER_PLANT_CD = GT_SUPPLIER_PLANT_CD,
                    CHANGED_BY = "%" + param.CHANGE_BY + "%",
                    SEND_DT  = param.SEND_DATE,
                    SYNC_DT = param.SYNC_DATE
                };

                Result = db.Fetch<PartMasterMaintenance>("Master/PartMasterMaintenance/Search", args);

                //return new List<PartMasterMaintenance>();
            }
            finally
            {
                db.Close();
            }
            return Result;

        }

        public void Delete(PartMasterMaintenance[] objs)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();

            try
            {
                foreach (PartMasterMaintenance obj in objs)
                {
                    dynamic args = new
                    {
                        obj.SUB_SUPPLIER_CD
                    };

                    db.Execute("Master/PartMasterMaintenance/Delete", args);
                }
            }
            finally
            {
                db.Close();
            }
        }

        public IList<PartMasterMaintenance> Generate(PartMasterMaintenanceSearch param, string UserId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<PartMasterMaintenance> Result;
            try
            {
                Result = db.Fetch<PartMasterMaintenance>("ASN/PartMasterMaintenance/Generate", new
                {
                    param.SUPPLIER_CD,
                    param.COMPANY_CD,
                    param.QTY,
                    param.PALLETE_CD,
                    UserId
                });
            }
            finally
            {
                db.Close();
            }

            return Result;

        }


        public int Count(PartMasterMaintenanceSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result;
            try
            {
                string GT_SUPPLIER_CD = "";
                string GT_SUPPLIER_PLANT_CD = "";
                string SUPPLIER_CD = "";
                string SUPPLIER_PLANT_CD = "";
                string SUB_SUPPLIER_CD = "";
                string SUB_SUPPLIER_PLANT_CD = "";

                if (param.GT_SUPPLIER_CD != null && param.GT_SUPPLIER_CD != "")
                {
                    GT_SUPPLIER_CD = param.GT_SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                    GT_SUPPLIER_PLANT_CD = param.GT_SUPPLIER_CD.Substring(5).Replace("-", "");
                }

                if (param.SUPPLIER_CD != null && param.SUPPLIER_CD != "")
                {
                    SUPPLIER_CD = param.SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                    SUPPLIER_PLANT_CD = param.SUPPLIER_CD.Substring(5).Replace("-", "");
                }

                if (param.SUB_SUPPLIER_CD != null && param.SUB_SUPPLIER_CD != "")
                {
                    SUB_SUPPLIER_CD = param.SUB_SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                    SUB_SUPPLIER_PLANT_CD = param.SUB_SUPPLIER_CD.Substring(5).Replace("-", "");
                }

                result = db.SingleOrDefault<int>("Master/PartMasterMaintenance/CountSearch",
                   new
                   {
                       CREATED_DT_FROM = param.CHANGED_DT_FR,
                       CREATED_DT_TO = param.CHANGED_DT_TO,
                       VALID_DT_FROM = param.VALID_FROM_FR,
                       VALID_DT_TO = param.VALID_FROM_TO,
                       PALLETIZE_CD = param.PALLETIZE_CD,
                       MAINTAIN_STS = param.MAINTAIN_STS,
                       LOCATION_GRP_CD = "%" + param.LOCATION_GROUP_CD + "%",
                       PART_NAME = "%" + param.PART_NAME + "%",
                       PART_NO = "%" + param.PART_NO + "%",
                       SUPPLIER_CD = SUPPLIER_CD,
                       SUPPLIER_PLANT_CD = SUPPLIER_PLANT_CD,
                       SUB_SUPPLIER_CD = SUB_SUPPLIER_CD,
                       SUB_SUPPLIER_PLANT_CD = SUB_SUPPLIER_PLANT_CD,
                       GT_SUPPLIER_CD = GT_SUPPLIER_CD,
                       GT_SUPPLIER_PLANT_CD = GT_SUPPLIER_PLANT_CD,
                       CHANGED_BY = "%" + param.CHANGE_BY + "%",
                       SEND_DT = param.SEND_DATE,
                       SYNC_DT = param.SYNC_DATE
                   });
                
                
            }
            finally
            {
                db.Close();
            }
            return result;
        }

        public void UpdateLastSeq(PartMasterMaintenanceSearch param, string UserId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                db.Execute("Master/PartMasterMaintenance/UpdateSeq", new
                {
                    param.SUPPLIER_CD,
                    param.QTY,
                    USER_ID = UserId
                });
            }
            finally
            {
                db.Close();
            }

        }

        public string SaveAdd(PartMasterMaintenance obj, string userid)
        {
            string result;
            IDBContext db = DatabaseManager.Instance.GetContext();
            string SUB_SUPPLIER_CD = obj.SUB_SUPPLIER_CD;
            string SUPPLIER_CD = obj.SUPPLIER_CD;

            if (!string.IsNullOrEmpty(obj.SUB_SUPPLIER_CD))
            {
                SUB_SUPPLIER_CD = obj.SUB_SUPPLIER_CD.Trim();
            }
            if (!string.IsNullOrEmpty(obj.SUPPLIER_CD))
            {
                SUPPLIER_CD = obj.SUPPLIER_CD.Trim();
            }
            try
            {
                result = db.SingleOrDefault<string>("Master/PartMasterMaintenance/SaveAdd",
                       new
                       {
                           SUB_SUPPLIER_CD,
                           SUPPLIER_CD,
                           obj.SUPPLIER_PLANT_CD,
                           //obj.SUPPLIER_NAME,
                           USER_ID = userid
                       });
            }
            finally
            {
                db.Close();
            }
            return result;
        }

        public int SaveEdit(PartMasterMaintenance obj, string userid)
        {
            int result;
            IDBContext db = DatabaseManager.Instance.GetContext();
            string GT_SUPPLIER_CD = "";
            string GT_SUPPLIER_PLANT_CD = "";
            string SUPPLIER_CD = "";
            string SUPPLIER_PLANT_CD = "";
            string SUB_SUPPLIER_CD = "";
            string SUB_SUPPLIER_PLANT_CD = "";

            if (obj.GT_SUPPLIER_CD != null && obj.GT_SUPPLIER_CD != "")
            {
                GT_SUPPLIER_CD = obj.GT_SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                GT_SUPPLIER_PLANT_CD = obj.GT_SUPPLIER_CD.Substring(5).Replace("-", "");
            }

            if (obj.SUPPLIER_CD != null && obj.SUPPLIER_CD != "")
            {
                SUPPLIER_CD = obj.SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                SUPPLIER_PLANT_CD = obj.SUPPLIER_CD.Substring(5).Replace("-", "");
            }

            if (obj.SUB_SUPPLIER_CD != null && obj.SUB_SUPPLIER_CD != "")
            {
                SUB_SUPPLIER_CD = obj.SUB_SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                SUB_SUPPLIER_PLANT_CD = obj.SUB_SUPPLIER_CD.Substring(5).Replace("-", "");
            }
            try
            {
                dynamic args = new
                {
                    SUB_SUPPLIER_CD,
                    SUPPLIER_CD,
                    obj.PART_NO,
                    obj.DOCK_CD,
                    obj.SUPPLIER_PLANT_CD,
                    obj.PCK_TYPE,
                    obj.KANBAN_NO,
                    obj.RE_EXPORT_CD,
                    //obj.SUPPLIER_NAME,
                    USER_ID = userid
                };
                result = db.Execute("Master/PartMasterMaintenance/SaveEdit", args);
            }
            finally
            {
                db.Close();
            }
            return result;
        }

        public int SaveEditUpload(PartMasterMaintenanceUpload obj, string userid)
        {
            int result;
            IDBContext db = DatabaseManager.Instance.GetContext();
            string GT_SUPPLIER_CD = "";
            string GT_SUPPLIER_PLANT_CD = "";
            string SUPPLIER_CD = "";
            string SUPPLIER_PLANT_CD = "";
            string SUB_SUPPLIER_CD = "";
            string SUB_SUPPLIER_PLANT_CD = "";

            //if (obj.GT_SUPPLIER_CD != null && obj.GT_SUPPLIER_CD != "")
            //{
            //    GT_SUPPLIER_CD = obj.GT_SUPPLIER_CD.Substring(0, 5).Replace("-", "");
            //    GT_SUPPLIER_PLANT_CD = obj.GT_SUPPLIER_CD.Substring(5).Replace("-", "");
            //}

            if (obj.SUPPLIER_CD != null && obj.SUPPLIER_CD != "")
            {
                SUPPLIER_CD = obj.SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                SUPPLIER_PLANT_CD = obj.SUPPLIER_CD.Substring(5).Replace("-", "");
            }

            if (obj.SUB_SUPPLIER_CD != null && obj.SUB_SUPPLIER_CD != "")
            {
                SUB_SUPPLIER_CD = obj.SUB_SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                SUB_SUPPLIER_PLANT_CD = obj.SUB_SUPPLIER_CD.Substring(5).Replace("-", "");
            }
            try
            {
                dynamic args = new
                {
                    SUB_SUPPLIER_CD,
                    SUPPLIER_CD,
                    obj.PART_NO,
                    obj.DOCK_CD,
                    obj.SUPPLIER_PLANT_CD,
                    obj.PCK_TYPE,
                    obj.KANBAN_NO,
                    obj.RE_EXPORT_CD,
                    //obj.SUPPLIER_NAME,
                    USER_ID = userid
                };
                result = db.Execute("Master/PartMasterMaintenance/SaveEditUpload", args);
            }
            finally
            {
                db.Close();
            }
            return result;
        }

        public IList<PartMasterMaintenance> Submit(PartMasterMaintenanceSearch param, long rowStart, long rowEnd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<PartMasterMaintenance> Result;
            try
            {
                string GT_SUPPLIER_CD = "";
                string GT_SUPPLIER_PLANT_CD = "";
                string SUPPLIER_CD = "";
                string SUPPLIER_PLANT_CD = "";
                string SUB_SUPPLIER_CD = "";
                string SUB_SUPPLIER_PLANT_CD = "";

                if (param.GT_SUPPLIER_CD != null && param.GT_SUPPLIER_CD != "")
                {
                    GT_SUPPLIER_CD = param.GT_SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                    GT_SUPPLIER_PLANT_CD = param.GT_SUPPLIER_CD.Substring(5).Replace("-", "");
                }

                if (param.SUPPLIER_CD != null && param.SUPPLIER_CD != "")
                {
                    SUPPLIER_CD = param.SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                    SUPPLIER_PLANT_CD = param.SUPPLIER_CD.Substring(5).Replace("-", "");
                }

                if (param.SUB_SUPPLIER_CD != null && param.SUB_SUPPLIER_CD != "")
                {
                    SUB_SUPPLIER_CD = param.SUB_SUPPLIER_CD.Substring(0, 5).Replace("-", "");
                    SUB_SUPPLIER_PLANT_CD = param.SUB_SUPPLIER_CD.Substring(5).Replace("-", "");
                }



                dynamic args = new
                {
                    RowStart = rowStart,
                    RowEnd = rowEnd,
                    CHANGED_DT_FROM = param.CHANGED_DT_FR,
                    CHANGED_DT_TO = param.CHANGED_DT_TO,
                    VALID_DT_FROM = param.VALID_FROM_FR,
                    VALID_DT_TO = param.VALID_FROM_TO,
                    PALLETIZE_CD = param.PALLETIZE_CD,
                    MAINTAIN_STS = param.MAINTAIN_STS,
                    LOCATION_GRP_CD = "%" + param.LOCATION_GROUP_CD + "%",
                    PART_NAME = "%" + param.PART_NAME + "%",
                    PART_NO = "%" + param.PART_NO + "%",
                    SUPPLIER_CD = SUPPLIER_CD,
                    SUPPLIER_PLANT_CD = SUPPLIER_PLANT_CD,
                    SUB_SUPPLIER_CD = SUB_SUPPLIER_CD,
                    SUB_SUPPLIER_PLANT_CD = SUB_SUPPLIER_PLANT_CD,
                    GT_SUPPLIER_CD = GT_SUPPLIER_CD,
                    GT_SUPPLIER_PLANT_CD = GT_SUPPLIER_PLANT_CD,
                    CHANGED_BY = "%" + param.CHANGE_BY + "%",
                    SEND_DT = param.SEND_DATE,
                    SYNC_DT = param.SYNC_DATE
                };

                Result = db.Fetch<PartMasterMaintenance>("Master/PartMasterMaintenance/Submit", args);

                //return new List<PartMasterMaintenance>();
            }
            finally
            {
                db.Close();
            }
            return Result;

        }
    }
}