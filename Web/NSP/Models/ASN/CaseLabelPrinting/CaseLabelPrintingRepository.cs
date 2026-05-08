using System.Collections.Generic;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.ASN.CaseLabelPrinting
{
    public class CaseLabelPrintingRepository
    {
        #region Singleton
        private static readonly CaseLabelPrintingRepository instance = new CaseLabelPrintingRepository();
        static CaseLabelPrintingRepository()
        {

        }
        private CaseLabelPrintingRepository()
        {

        }
        public static CaseLabelPrintingRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion

        public IList<CaseLabelPrinting> Search(CaseLabelPrintingSearch param, long rowStart, long rowEnd)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<CaseLabelPrinting> Result;
            try
            {
                return new List<CaseLabelPrinting>();
            }
            finally
            {
                db.Close();
            }

        }

        public IList<CaseLabelPrinting> Generate(CaseLabelPrintingSearch param, string UserId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            IList<CaseLabelPrinting> Result;
            try
            {
                Result = db.Fetch<CaseLabelPrinting>("ASN/CaseLabelPrinting/Generate", new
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


        public int Count(CaseLabelPrintingSearch param)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            int result;
            try
            {

                result = 0;

            }
            finally
            {
                db.Close();
            }
            return result;
        }

        public void UpdateLastSeq(CaseLabelPrintingSearch param, string UserId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                db.Execute("ASN/CaseLabelPrinting/UpdateSeq", new
                {
                    param.SUPPLIER_CD,
                    param.QTY,
                    USER_ID = UserId,
                    DOCK_CD = param.PALLETE_CD
                });
            }
            finally
            {
                db.Close();
            }



        }

        public ValidationResult ValidateGenerate(CaseLabelPrintingSearch param, string UserId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                // Use the updated stored procedure with new validation logic
                var results = db.Fetch<ValidationResult>("ASN/CaseLabelPrinting/ValidateGenerate", new
                {
                    SUPPLIER_CD = param.SUPPLIER_CD,
                    DOCK_CD = param.PALLETE_CD,
                    QTY = int.Parse(param.QTY)
                });

                // Get the first result or create default response
                ValidationResult result;
                if (results != null && results.Count > 0)
                {
                    result = results[0];

                    // Auto-initialize if no sequences found (ErrorCode = 1)
                    if (result.ErrorCode == 1)
                    {
                        string supplierCd = param.SUPPLIER_CD.Substring(0, 4);
                        string plantCd = param.SUPPLIER_CD.Substring(5, 1);
                        string dockCd = param.PALLETE_CD.Substring(0, 1);
                        string userId = UserId;


                        var initResult = InitializeSequences(supplierCd, plantCd, dockCd, userId);

                        if (initResult.ErrorCode == 0)
                        {
                            // Re-validate after initialization
                            var revalidateResults = db.Fetch<ValidationResult>("ASN/CaseLabelPrinting/ValidateGenerate", new
                            {
                                SUPPLIER_CD = param.SUPPLIER_CD,
                                DOCK_CD = param.PALLETE_CD,
                                QTY = int.Parse(param.QTY)
                            });

                            if (revalidateResults != null && revalidateResults.Count > 0)
                            {
                                result = revalidateResults[0];
                            }
                        }
                    }
                }
                else
                {
                    result = new ValidationResult
                    {
                        ErrorCode = 0,
                        ErrorMessage = "Success"
                    };
                }

                return result;
            }
            finally
            {
                db.Close();
            }
        }

        public InitializationResult InitializeSequences(string supplierCd, string plantCd, string dockCd, string userId)
        {
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                var results = db.Fetch<InitializationResult>("ASN/CaseLabelPrinting/InitialCaseLabel", new
                {
                    SUPPLIER_CD = supplierCd,
                    SUPPLIER_PLANT_CD = plantCd,
                    INITIAL_PALLETIZE = dockCd,
                    USER_ID = userId
                });

                // Get the first result or create default response
                InitializationResult result;
                if (results != null && results.Count > 0)
                {
                    result = results[0];
                }
                else
                {
                    result = new InitializationResult
                    {
                        ErrorCode = 0,
                        ErrorMessage = "Success",
                        TotalSequences = 0
                    };
                }

                return result;
            }
            finally
            {
                db.Close();
            }
        }
    }

    public class ValidationResult
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public int AvailableCount { get; set; }
        public int RequestedQuantity { get; set; }
    }

    public class InitializationResult
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public int TotalSequences { get; set; }
    }
}