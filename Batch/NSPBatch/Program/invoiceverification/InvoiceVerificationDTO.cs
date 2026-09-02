using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

 namespace NSPBatch.InvoiceVerification
{
    public class InvoiceVerificationDTO
    {
        #region CommonModel
        public int ProcessId { get; set; }
        public string UserId { get; set; }
        public string Result { get; set; }

        public string ResultDecimal { get; set; }
        //added by FID)Jodi 2024-12-23 
        public string GROUPING_LVL { get; set; }
        
        public string SupplierCd { get; set; }
        public string FunctionId { get; set; }
        public string Param1 { get; set; }
        public string Param2 { get; set; }
        public string Param3 { get; set; }
        public string Param4 { get; set; }
        public string Param5 { get; set; }
        public string Trigger { get; set; }
        public string TransactionType { get; set; }
        public string GrNumber { get; set; }
        public string InvNumber { get; set; }



        public int RUN_PROCESS_ID { get; set; }
        public int FUNCTION_LOCKED { get; set; }
        #endregion

        #region Invoice Staging
        public string SCREEN_MODE { get; set; }
        public string PO_CATEGORY { get; set; }
        public string TRANS_TYPE_CD { get; set; }
        public string CURR_CD { get; set; }
        public string TOTAL_GR_SA { get; set; }

        public string SUPP_CD { get; set; }
        public string PRIVATE_KEY { get; set; }
        public string INV_SOURCE { get; set; }
        public string INV_NO { get; set; }
        public string INV_DT { get; set; }

        public string TAX_AMT_BASE { get; set; }
        public string TAX_AMT { get; set; }
        public string WHT_CD { get; set; }
        public string WHT_AMT_BASE { get; set; }
        public string WHT_AMT { get; set; }

        public string TAX_CD { get; set; }
        public string TAX_NO { get; set; }
        public string TAX_DT { get; set; }
        public string LUXURY_TAX_AMT { get; set; }
        public string TTL_INV_AMT { get; set; }

        public string TAX_ART22_AMT { get; set; }
        public string GR_NO { get; set; }

        public string GR_ITEM_NO { get; set; }
        public string EXPIRED_VAT_FLAG { get; set; }
        public string INV_TEXT { get; set; }
        #endregion

        #region Invoice Staging Document
        public string DOC_TYPE { get; set; }
        public int DOC_SEQ { get; set; }
        public string DOC_NEW_NM { get; set; }
        public string DOC_ORI_NM { get; set; }
        public string DOC_TEMP_FOLDER { get; set; }
        public string DOC_ACTION { get; set; }
        #endregion

        #region Invoice Document
        public string Doc_InvNo { get; set; }
        public string Doc_SuppCd { get; set; }
        public string Doc_DocType { get; set; }
        public int Doc_DocSeq { get; set; }
        public string Doc_GrNo { get; set; }
        public string Doc_TransTypeCd { get; set; }

        public string Doc_DocFilePath { get; set; }
        public string Doc_OriFileNm { get; set; }
        public string Doc_FileNm { get; set; }

        public string Doc_UserId { get; set; }
        #endregion
    }


    public class VAT_IN_ScanBarcode
    {
        public String kdJenisTransaksi { get; set; }
        public String fgPengganti { get; set; }
        public String noFaktur { get; set; }
        public DateTime TanggalFaktur { get; set; }
        public String NPWPPenjual { get; set; }
        public String NamaPenjual { get; set; }
        public String AlamatPenjual { get; set; }
        public String NPWPLawanTrans { get; set; }
        public String NamaLawanTrans { get; set; }
        public String AlamatLawanTrans { get; set; }
        public String JmlDPP { get; set; }
        public String JmlPPN { get; set; }
        public String JmlPPnBM { get; set; }
        public String StatusApproval { get; set; }
        public String StatusFaktur { get; set; }
        public List<detailTransaksi> DetailTransaksi { get; set; }
        public string ErrorMessage { get; set; }
        public string Url { get; set; }
        public string QRPath { get; set; }
        public int IsOriginalTaxExist { get; set; } // 1 = True; 0 = False;
    }

    public class detailTransaksi
    {
        public String fgPengganti { get; set; }
        public String noFaktur { get; set; }
        public String Nama { get; set; }
        public String HargaSatuan { get; set; }
        public String JmlBarang { get; set; }
        public String HargaTotal { get; set; }
        public String Diskon { get; set; }
        public String DPP { get; set; }
        public String PPN { get; set; }
        public String TarifPPnBM { get; set; }
        public String PPnBM { get; set; }
    }

    public class EFakturConfigDTO
    {
        public String TargetHeaderTable { get; set; }
        public String TargetDetailTable { get; set; }
        public String HeaderName { get; set; }
        public String DetailName { get; set; }
        public List<FieldMapDTO> HeaderFields { get; set; }
        public List<FieldMapDTO> DetailFields { get; set; }
    }

    public class FieldMapDTO
    {
        public string fieldName { get; set; }
        public string fieldMap { get; set; }
    }

}
