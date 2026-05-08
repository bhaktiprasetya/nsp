using NSP.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;



namespace NSP.Models.ASN.DeliveryNoteCreation
{
    public class DeliveryNoteCreationRepository
    {
        #region Singleton
        private static readonly DeliveryNoteCreationRepository instance = new DeliveryNoteCreationRepository();
        static DeliveryNoteCreationRepository()
        {

        }
        private DeliveryNoteCreationRepository()
        {

        }
        public static DeliveryNoteCreationRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion
        public IList<DeliveryNoteCreation> Search(DeliveryNoteCreation param, long rowStart, long rowEnd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<DeliveryNoteCreation> Result;
            try
            {
                dynamic args = new
                {
                    param.COMPANY_CD,
                    param.CREATED_BY,
                    RowStart = rowStart,
                    RowEnd = rowEnd
                };

                Result = db.Fetch<DeliveryNoteCreation>("ASN/DeliveryNoteASNCreation/ASNSearch", args);

            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public IList<DeliveryNoteCreation> SearchTotalASN(DeliveryNoteCreation param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<DeliveryNoteCreation> Result;
            try
            {
                dynamic args = new
                {
                    param.COMPANY_CD,
                    param.CREATED_BY,
                };

                Result = db.Fetch<DeliveryNoteCreation>("ASN/DeliveryNoteASNCreation/SearchTotalASN", args);

            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public IList<DeliveryNoteCreationSubmanifest> Search(DeliveryNoteCreationSubmanifestSearch param, long rowStart, long rowEnd)
        {

            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<DeliveryNoteCreationSubmanifest> Result;
            try
            {
                dynamic args = new
                {
                    param.PART_NO_SRC,
                    param.SUPPLIER_CD_SRC,
                    //param.SUPPLIER_PLANT,
                    param.SUB_SUPP_CD_SRC,
                    //param.SUB_SUPP_PLANT,
                    param.MANIFEST_NO_SRC,
                    param.PO_DATE_FROM_SRC,
                    param.PO_DATE_TO_SRC,
                    param.ORDER_TYPE_SRC,
                    param.PALLETIZE_CD_SRC,
                    param.COMPANY_CD,
                    param.PO_NO_SRC,
                    RowStart = rowStart,
                    RowEnd = rowEnd
                };

                Result = db.Fetch<DeliveryNoteCreationSubmanifest>("ASN/DeliveryNoteASNCreation/SubmanifestSearch", args);

            }
            finally
            {
                db.Close();
            }
            return Result;
        }
        public int Count(DeliveryNoteCreation param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int Result;
            try
            {
                Result = db.SingleOrDefault<int>("ASN/DeliveryNoteASNCreation/ASNCount",
                new
                {
                    param.MANIFEST_NO,
                    param.CREATED_BY,
                    param.COMPANY_CD
                });

            }
            finally
            {
                db.Close();
            }
            return Result;
        }
        public int Count(DeliveryNoteCreationSubmanifestSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int Result;
            try
            {
                Result = db.SingleOrDefault<int>("ASN/DeliveryNoteASNCreation/SubmanifestCount",
                new
                {
                    param.MANIFEST_NO_SRC,
                    param.PO_DATE_FROM_SRC,
                    param.PO_DATE_TO_SRC,
                    param.ORDER_TYPE_SRC,
                    param.PALLETIZE_CD_SRC,
                    param.PART_NO_SRC,
                    param.SUPPLIER_CD_SRC,
                    param.SUB_SUPP_CD_SRC,
                    param.COMPANY_CD
                });

            }
            finally
            {
                db.Close();
            }
            return Result;
        }
        public IList<ComboboxModel> GetCaseNoGridDropdown(string param)
        {

            IDBContext db = DatabaseManager.Instance.GetContext();
            dynamic args = new
            {
                param = param
            };
            IList<ComboboxModel> result = db.Fetch<ComboboxModel>("ASN/DeliveryNoteASNCreation/GetCaseNoGridDropdown", args);
            db.Close();
            return result.ToList();
        }
        public IList<ComboboxModel> GetCaseRitDropdown(string DELIVERY_DT, string ROUTE, string COMPANY_CD, string DOCK_CD, string username, string MAIN_SUPP, string SUB_SUPP)
        {

            IDBContext db = DatabaseManager.Instance.GetContext();
            dynamic args = new
            {
                DELIVERY_DT = DELIVERY_DT,
                ROUTE = ROUTE,
                COMPANY_CD = COMPANY_CD,
                DOCK_CD = DOCK_CD,
                USER_ID = username,
                MAIN_SUPP = MAIN_SUPP,
                SUB_SUPP = SUB_SUPP
            };
            IList<ComboboxModel> result = db.Fetch<ComboboxModel>("ASN/DeliveryNoteASNCreation/GetRitGridDropdown", args);
            db.Close();
            return result.ToList();
        }
        public string SubmitSubmanifest(List<DeliveryNoteCreation> obj, string USERNAME)
        {
            string result = "";
            IDBContext db = DatabaseManager.Instance.GetContext();

            foreach (var data in obj)
            {
                if (data.SUB_SUPP?.Length > 4)
                {
                    data.SUB_SUPP_CD = data.SUB_SUPP.Substring(0, 4);
                    data.SUB_SUPP_PLANT = data.SUB_SUPP.Substring(5, 1);
                }
                if (data.SUPPLIER?.Length > 4)
                {
                    data.SUPPLIER_CD = data.SUPPLIER.Substring(0, 4);
                    data.SUPPLIER_PLANT = data.SUPPLIER.Substring(5, 1);
                }

                string MANIFEST_NO = data.MANIFEST_NO;
                string MANIFEST_ITEM = data.ITEM_NO;
                string PO_NO = data.PO_NO;
                string ORDER_TYPE = data.ORDER_TYPE;
                string PART_NO = data.PART_NO;
                string PART_NAME = data.PART_NAME;
                int REMAIN_QTY = data.REMAIN_QTY;
                string SUPPLIER_CD = data.SUPPLIER_CD;
                string SUPPLIER_PLANT = data.SUPPLIER_PLANT;
                string SUB_SUPP_CD = data.SUB_SUPP_CD;
                string SUB_SUPP_PLANT = data.SUB_SUPP_PLANT;
                string ROUTE = data.SUB_ROUTE_CD;
                string PALLETIZE_CD = data.PALLETIZE_CD;
                string DOCK_CD = data.DOCK_CD;
                DateTime ORDER_DATE = data.ORDER_DATE;
                int DELIVERY_QTY = data.DELIVERY_QTY;
                int ORDER_QTY = data.ORDER_QTY;
                //string SEQ_NO = data.SEQ_NO; 
                //

                try
                {
                    result = db.SingleOrDefault<string>("ASN/DeliveryNoteASNCreation/SubmanifestSubmit",
                           new
                           {
                               MANIFEST_NO,
                               MANIFEST_ITEM,
                               PO_NO,
                               ORDER_TYPE,
                               PART_NO,
                               PART_NAME,
                               REMAIN_QTY,
                               USERNAME,
                               SUPPLIER_CD,
                               SUPPLIER_PLANT,
                               SUB_SUPP_CD,
                               SUB_SUPP_PLANT,
                               ROUTE,
                               PALLETIZE_CD,
                               DOCK_CD,
                               ORDER_DATE,
                               DELIVERY_QTY,
                               ORDER_QTY
                               //SEQ_NO
                           });
                }
                finally
                {
                    db.Close();
                }
            }
            return result;
        }
        public string SaveAdd(DeliveryNoteCreation obj, string userid)
        {
            if (obj.SUB_SUPP?.Length > 4)
            {
                obj.SUB_SUPP_CD = obj.SUB_SUPP.Substring(0, 4);
                obj.SUB_SUPP_PLANT = obj.SUB_SUPP.Substring(5, 1);
            }
            if (obj.SUPPLIER?.Length > 4)
            {
                obj.SUPPLIER_CD = obj.SUPPLIER.Substring(0, 4);
                obj.SUPPLIER_PLANT = obj.SUPPLIER.Substring(5, 1);
            }

            string result;
            IDBContext db = DatabaseManager.Instance.GetContext();
            string MANIFEST_NO = obj.MANIFEST_NO;
            string MANIFEST_ITEM = obj.MANIFEST_ITEM;
            string PO_NO = obj.PO_NO;
            int DELIVERY_QTY = obj.DELIVERY_QTY;
            string DELIVERY_DT = obj.DELIVERY_DT.ToString("yyyy/MM/dd");
            string RIT = obj.RIT;
            //string RIT_ADDITIONAL = obj.RIT_ADDITIONAL;
            string CASE_NO = obj.CASE_NO.ToUpper();
            string SUPP_REFF_1 = obj.SUPP_REFF_1;
            string SUPP_REFF_2 = obj.SUPP_REFF_2;
            string SUPPLIER_CD = obj.SUPPLIER_CD;
            string SUPPLIER_PLANT = obj.SUPPLIER_PLANT;
            string SUB_SUPP_CD = obj.SUB_SUPP_CD;
            string SUB_SUPP_PLANT = obj.SUB_SUPP_PLANT;
            string DOCK_CD = obj.DOCK_CD;
            string SEQ_NO = obj.SEQ_NO;


            try
            {
                result = db.SingleOrDefault<string>("ASN/DeliveryNoteASNCreation/ASNSaveEdit",
                       new
                       {
                           SUPPLIER_CD,
                           SUPPLIER_PLANT,
                           SUB_SUPP_CD,
                           SUB_SUPP_PLANT,
                           MANIFEST_ITEM,
                           MANIFEST_NO,
                           PO_NO,
                           DELIVERY_QTY,
                           DELIVERY_DT,
                           RIT,
                           //RIT_ADDITIONAL,
                           CASE_NO,
                           SUPP_REFF_1,
                           SUPP_REFF_2,
                           USER_ID = userid,
                           DOCK_CD,
                           SEQ_NO
                       });
            }
            finally
            {
                db.Close();
            }
            return result;
        }
        public void DeleteRow(DeliveryNoteCreation[] objs)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                foreach (DeliveryNoteCreation obj in objs)
                {
                    dynamic args = new
                    {
                        //obj.SUPPLIER_CD,
                        //obj.SUPPLIER_PLANT,
                        //obj.SUB_SUPP_CD,
                        //obj.SUB_SUPP_PLANT,
                        obj.MANIFEST_NO,
                        obj.MANIFEST_ITEM,
                        obj.PO_NO,
                        obj.PART_NO,
                        obj.CASE_NO,
                        obj.ROUTE,
                        obj.RIT,
                        obj.SEQ_NO,
                        obj.COMPANY_CD
                        //obj.DELIVERY_DT
                    };

                    db.Execute("ASN/DeliveryNoteASNCreation/ASNDeleteRow", args);
                }
            }
            finally
            {
                db.Close();
            }
        }

        public string SubmitASN(DeliveryNoteCreation objs, string USER_ID)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string Result;
            try
            {
                Result = db.SingleOrDefault<string>("ASN/DeliveryNoteASNCreation/ASNSubmitManifest", new
                {
                    USER_ID,
                    SUPPLIER_CD = objs.COMPANY_CD
                });
            }
            finally
            {
                db.Close();
            }

            return Result;
        }



        public void DeleteAllRow(DeliveryNoteCreation[] objs, string USERNAME, string COMPANY_CD)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();

            try
            {

                dynamic args = new
                {
                    USERNAME,
                    COMPANY_CD
                };

                db.Execute("ASN/DeliveryNoteASNCreation/ASNDeleteAllRow", args);

            }
            finally
            {
                db.Close();
            }
        }

        public string IsCaseNoExists(DeliveryNoteCreation param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string Result;
            try
            {
                Result = db.SingleOrDefault<string>("ASN/DeliveryNoteASNCreation/IsCaseNoExists",
                new
                {
                    param.CASE_NO,
                });

            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public string IsPalletizeExists(DeliveryNoteCreation param, string USERNAME, string COMPANY_CD)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string Result;
            try
            {
                Result = db.SingleOrDefault<string>("ASN/DeliveryNoteASNCreation/IsPalletizeExists",
                new
                {
                    param.CASE_NO,
                    param.MANIFEST_NO,
                    param.MANIFEST_ITEM,
                    COMPANY_CD,
                    USERNAME
                });

            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public string IsCaseNoActive(DeliveryNoteCreation param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string Result;
            try
            {
                Result = db.SingleOrDefault<string>("ASN/DeliveryNoteASNCreation/IsCaseNoActive",
                new
                {
                    param.CASE_NO,
                    param.DELIVERY_DT
                });

            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public string IsCaseNoCantbeUsed(DeliveryNoteCreation param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string Result;
            try
            {
                Result = db.SingleOrDefault<string>("ASN/DeliveryNoteASNCreation/IsCaseNoCantbeUsed",
                new
                {
                    param.CASE_NO
                });

            }
            finally
            {
                db.Close();
            }
            return Result;
        }
    }

}