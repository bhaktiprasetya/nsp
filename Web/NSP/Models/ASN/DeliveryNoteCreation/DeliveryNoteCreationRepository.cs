using NPOI.SS.Formula.Functions;
using System.Collections.Generic;
using NSP.Models.Common;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;
using System.Linq;
using System.Web.Routing;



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
        public IList<DeliveryNoteCreationSubmanifest> Search(DeliveryNoteCreationSubmanifestSearch param, long rowStart, long rowEnd)
        {
            
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<DeliveryNoteCreationSubmanifest> Result;
            try
            {
                dynamic args = new
                {
                    param.MANIFEST_NO_SRC,
                    param.PO_DATE_SRC,
                    param.ORDER_TYPE_SRC,
                    param.DOCK_CD_SRC,
                    param.COMPANY_CD,
                    RowStart = rowStart,
                    RowEnd = rowEnd,
                    PALLETIZE_CD = param.PALLETE_CD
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
                    param.MANIFEST_NO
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
                    param.PO_DATE_SRC,
                    param.ORDER_TYPE_SRC,
                    param.DOCK_CD_SRC,
                    param.COMPANY_CD,
                    PALLETIZE_CD = param.PALLETE_CD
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
        public IList<ComboboxModel> GetCaseRitDropdown(string DELIVERY_DT, string ROUTE, string COMPANY_CD)
        {

            IDBContext db = DatabaseManager.Instance.GetContext();
            dynamic args = new
            {
                DELIVERY_DT = DELIVERY_DT,
                ROUTE = ROUTE,
                COMPANY_CD = COMPANY_CD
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
                string MANIFEST_NO = data.MANIFEST_NO;
                string MANIFEST_ITEM = data.ITEM_NO;
                string PO_NO = data.PO_NO;
                string ORDER_TYPE = data.ORDER_TYPE;
                string PART_NO = data.PART_NO;
                string PART_NAME = data.PART_NAME;
                int REMAIN_QTY = data.REMAIN_QTY;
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
                               USERNAME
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
            string result;
            IDBContext db = DatabaseManager.Instance.GetContext();
            string MANIFEST_NO = obj.MANIFEST_NO;
            string MANIFEST_ITEM = obj.MANIFEST_ITEM;
            string PO_NO = obj.PO_NO;
            int DELIVERY_QTY = obj.DELIVERY_QTY;
            string DELIVERY_DT = obj.DELIVERY_DT.ToString("yyyy/MM/dd");
            string RIT = obj.RIT;
            string RIT_ADDITIONAL = obj.RIT_ADDITIONAL;
            string CASE_NO = obj.CASE_NO;
            string SUPP_REFF_1 = obj.SUPP_REFF_1;
            string SUPP_REFF_2 = obj.SUPP_REFF_2;
            try
            {
                result = db.SingleOrDefault<string>("ASN/DeliveryNoteASNCreation/ASNSaveEdit",
                       new
                       {
                           MANIFEST_ITEM,
                           MANIFEST_NO,
                           PO_NO,
                           DELIVERY_QTY,
                           DELIVERY_DT,
                           RIT,
                           RIT_ADDITIONAL,
                           CASE_NO,
                           SUPP_REFF_1,
                           SUPP_REFF_2,
                           USER_ID = userid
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
                }) ;
            }
            finally
            {
                db.Close();
            }

            return Result;
        }

          

        public void DeleteAllRow(DeliveryNoteCreation[] objs)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();

            try
            {

                //dynamic args = new
                //{
                //    objs[0].MANIFEST_NO,
                //};

                //db.Execute("ASN/DeliveryNoteASNCreation/ASNDeleteAllRow", args);
                db.Execute("ASN/DeliveryNoteASNCreation/ASNDeleteAllRow");

            }
            finally
            {
                db.Close();
            }
        }

        public bool IsCaseNoExists(DeliveryNoteCreation param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            bool Result;
            try
            {
                Result = db.SingleOrDefault<bool>("ASN/DeliveryNoteASNCreation/IsCaseNoExists",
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

        public bool IsPalletizeExists(DeliveryNoteCreation param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            bool Result;
            try
            {
                Result = db.SingleOrDefault<bool>("ASN/DeliveryNoteASNCreation/IsPalletizeExists",
                new
                {
                    param.CASE_NO,
                    param.PART_NO
                });

            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public bool IsCaseNoActive(DeliveryNoteCreation param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            bool Result;
            try
            {
                Result = db.SingleOrDefault<bool>("ASN/DeliveryNoteASNCreation/IsCaseNoActive",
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