using System.Collections.Generic;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.ASN.DeliveryNoteASNInquiry
{
    public class DeliveryNoteASNInquiryRepository
    {
        #region Singleton
        private static readonly DeliveryNoteASNInquiryRepository instance = new DeliveryNoteASNInquiryRepository();
        static DeliveryNoteASNInquiryRepository()
        {

        }
        private DeliveryNoteASNInquiryRepository()
        {

        }
        public static DeliveryNoteASNInquiryRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion

        public IList<DeliveryNoteASN> Search(DeliveryNoteASNSearch param, long rowStart, long rowEnd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<DeliveryNoteASN> Result;
            try
            {
                if (param.SearchType == "H")
                {
                    dynamic args = new
                    {
                        param.SUPPLIER_CD,
                        param.DOCK_CD,
                        param.ASN_NO,
                        param.ETD_FR,
                        param.ETD_TO,
                        param.COMPLETE_DT_FR,
                        param.COMPLETE_DT_TO,
                        param.CREATED_DT_FR,
                        param.CREATED_DT_TO,
                        param.SEND_DT_FR,
                        param.SEND_DT_TO,
                        param.STATUS,
                        param.SEND_ASN_FLAG,
                        param.COMPANY_CD,
                        param.ROUTE_RATE,
                        param.REF_NO,
                        param.SUB_MANIFEST_NO_H,
                        RowStart = rowStart,
                        RowEnd = rowEnd

                    };

                    Result = db.Fetch<DeliveryNoteASN>("ASN/DeliveryNoteASNInquiry/SearchHeader", args);
                }
                else if (param.SearchType == "D")
                {
                    dynamic args = new
                    {
                        param.SUPPLIER_CD,
                        param.DOCK_CD,
                        param.ASN_NO,
                        param.ETD_FR,
                        param.ETD_TO,
                        param.RECEIVE_DT_FR,
                        param.RECEIVE_DT_TO,
                        param.CREATED_DT_FR,
                        param.CREATED_DT_TO,
                        param.SEND_DT_FR,
                        param.SEND_DT_TO,
                        param.SUB_MANIFEST_NO,
                        param.COMPANY_CD,
                        param.ROUTE_RATE,
                        param.CASE_NO,
                        RowStart = rowStart,
                        RowEnd = rowEnd
                    };

                    Result = db.Fetch<DeliveryNoteASN>("ASN/DeliveryNoteASNInquiry/SearchDetail", args);
                }
                else
                {
                    Result = new List<DeliveryNoteASN>();
                }
            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public IList<DeliveryNoteASN> GetSubManifestNoByASNO(string ASN_NO)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<DeliveryNoteASN> Result;
            try
            {
                dynamic args = new
                {
                    ASN_NO = ASN_NO,
                };

                Result = db.Fetch<DeliveryNoteASN>("ASN/DeliveryNoteASNInquiry/GetSubManifestNoByASNO", args);
            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public IList<DeliveryNoteASN> GetCaseNo(string SUB_MANIFEST_NO)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<DeliveryNoteASN> Result;
            try
            {
                dynamic args = new
                {
                    SUB_MANIFEST_NO = SUB_MANIFEST_NO,
                };

                Result = db.Fetch<DeliveryNoteASN>("ASN/DeliveryNoteASNInquiry/GetCaseNo", args);
            }
            finally
            {
                db.Close();
            }
            return Result;
        }


        public int Count(DeliveryNoteASNSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result;
            try
            {
                if (param.SearchType == "H")
                {
                    result = db.SingleOrDefault<int>("ASN/DeliveryNoteASNInquiry/CountHeader",
                   new
                   {
                       param.SUPPLIER_CD,
                       param.DOCK_CD,
                       param.ASN_NO,
                       param.ETD_FR,
                       param.ETD_TO,
                       param.COMPLETE_DT_FR,
                       param.COMPLETE_DT_TO,
                       param.CREATED_DT_FR,
                       param.CREATED_DT_TO,
                       param.SEND_DT_FR,
                       param.SEND_DT_TO,
                       param.STATUS,
                       param.SEND_ASN_FLAG,
                       param.REF_NO,
                       param.COMPANY_CD,
                       param.ROUTE_RATE,
                       param.SUB_MANIFEST_NO_H
                   });
                }
                else if (param.SearchType == "D")
                {
                    result = db.SingleOrDefault<int>("ASN/DeliveryNoteASNInquiry/CountDetail",
                   new
                   {
                       param.SUPPLIER_CD,
                       param.DOCK_CD,
                       param.ASN_NO,
                       param.ETD_FR,
                       param.ETD_TO,
                       param.RECEIVE_DT_FR,
                       param.RECEIVE_DT_TO,
                       param.CREATED_DT_FR,
                       param.CREATED_DT_TO,
                       param.SEND_DT_FR,
                       param.SEND_DT_TO,
                       param.REF_NO,
                       param.SUB_MANIFEST_NO,
                       param.COMPANY_CD,
                       param.ROUTE_RATE,
                       param.CASE_NO
                   });
                }
                else
                {
                    result = 0;
                }
            }
            finally
            {
                db.Close();
            }
            return result;
        }


        public string IsETDInRange(DeliveryNoteASNSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string Result;
            try
            {
                Result = db.SingleOrDefault<string>("ASN/DeliveryNoteASNInquiry/IsETDInRange",
                new
                {
                    param.ETD_FR,
                    param.ETD_TO
                });

            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public string IsReceiveDateInRange(DeliveryNoteASNSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string Result;
            try
            {
                Result = db.SingleOrDefault<string>("ASN/DeliveryNoteASNInquiry/IsReceiveDateInRange",
                new
                {
                    param.RECEIVE_DT_FR,
                    param.RECEIVE_DT_TO
                });

            }
            finally
            {
                db.Close();
            }
            return Result;
        }

        public string IsCompleteDateInRange(DeliveryNoteASNSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            string Result;
            try
            {
                Result = db.SingleOrDefault<string>("ASN/DeliveryNoteASNInquiry/IsCompleteDateInRange",
                new
                {
                    param.COMPLETE_DT_FR,
                    param.COMPLETE_DT_TO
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