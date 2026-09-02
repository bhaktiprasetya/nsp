//using Common.STD.Base;
//using Common.STD.Util;
//using IBatisNet.Common.Logging;
//using System;
//using System.Collections.Generic;
//using System.Data.SqlClient;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Security.Cryptography;
//using ZXing;
//using System.Drawing;
//using Ghostscript.NET;
//using Ghostscript.NET.Rasterizer;
//using System.Drawing.Imaging;
//using ThoughtWorks.QRCode.Codec;
//using ThoughtWorks.QRCode.Codec.Data;
//using System.Xml;
//using System.Net;
//using GroupDocs.Parser;
//using GroupDocs.Parser.Data;
//using System.Threading;
//using System.Diagnostics;
//using ExcelLibrary.BinaryFileFormat;
//using NPOI.SS.Formula.Functions;
//using Rectangle = System.Drawing.Rectangle;
//using Microsoft.Office.Interop.Excel;
//using NPOI.XWPF.UserModel;
//using Spire.Pdf;

//namespace NSPBatch.InvoiceVerification
//{

//    //--------------------------------------------------------------------//
//    // Function Id   = 0303
//    // Module Id     = 03
//    // Function Name = Invoice Verification Batch
//    // Type Batch    = Batch ODB 
//    // Created By    = FID.Ahmad Thabib Mubarok
//    // Created Date  = 17-06-2023
//    //--------------------------------------------------------------------//
//    class InvoiceVerificationMain : CSTDBaseReport
//    {
       
//        private static readonly ILog log = LogManager.GetLogger(typeof(InvoiceVerificationMain));
//        public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
//        {
//            SqlConnection con = null;

//            Dictionary<String, Object> result = new Dictionary<string, object>();

//            String reportBatchName = "Invoice Verification Batch";
//            String FunctionID = "0303";
//            String ProcessSts = "";
//            int ErrorFlag = 0;
//            int ErrorFlagQrInvoice = 0;
//            int ErrorBusinessFlag = 0;
//            string ApprovalLevel = "", SupplierCd="",TransactionType="",GrNumber="",InvNumber="";
           
//            try
//            {
//                Console.WriteLine("Running Batch ODB :"+ reportBatchName);
//                con = CSTDDBUtil.GetNonPooledConnection;
//                //Step 1 a Start Log
//                Console.WriteLine("Step 1 a.Start Log");
//                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD001I", new String[] { reportBatchName }, "Start Process", userId);

                
//                string Mode = reportParameters[3];
//                InvoiceVerificationDTO dto = new InvoiceVerificationDTO();
//                dto.ProcessId = Int32.Parse(processId);
//                dto.UserId = userId;
//                dto.FunctionId = FunctionID;

//                //if (Mode == "ADD" || Mode=="UPLOAD" || Mode == "EDIT")
//                if (Mode == "ADD" || Mode == "EDIT")
//                {
//                    //step 1 b Insert TB_R_INV_LOG
//                    Console.WriteLine("Step 1 b.Insert TB_R_INV_LOG");
//                    CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.InsertInvLog", dto);
//                    //Step 2 Lock Checking
//                    Console.WriteLine("Step 2.Lock Checking");
//                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Lock Checking" }, "Lock Checking", userId);

//                    var startLock = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.CheckLock", dto);
//                    startLock[0].FUNCTION_LOCKED = 0; // bypass check lock because check locking move on preview invoice

//                    if (startLock[0].FUNCTION_LOCKED == 1)
//                    {
//                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD001E", new String[] { startLock[0].RUN_PROCESS_ID.ToString() }, "Lock Checking", userId);

//                        ErrorFlag = 1;
//                    }
//                    else
//                    {

//                        //Get Data Invoice Staging
//                        var DataStagingInvoice = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.GetStagingInvoice", dto);

//                        //Get Data Invoice Staging Document
//                        var DataStagingInvoiceDoc = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.GetStagingInvoiceDoc", dto);

//                        if (DataStagingInvoice.Count<1)
//                        {
//                            CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD001E", new String[] { processId }, "Check Data TB_S_INV_VERIF_H", userId);

//                            ErrorFlag = 1;
//                        }
//                        else
//                        {
//                            SupplierCd = DataStagingInvoice[0].SUPP_CD;
//                            TransactionType = DataStagingInvoice[0].TRANS_TYPE_CD;
//                            GrNumber = DataStagingInvoice[0].GR_NO;
//                            InvNumber = DataStagingInvoice[0].INV_NO;

//                            dto.SupplierCd = SupplierCd;
//                            dto.TransactionType = TransactionType;
//                            dto.GrNumber = GrNumber;
//                            dto.InvNumber = InvNumber;
//                            dto.ProcessId = Int32.Parse(processId);

//                            var CheckLockGr = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.CheckLockGr", dto);

//                            int CountLock = Int32.Parse(CheckLockGr[0].Result);

//                            CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Result Check Lock" }, "Total Gr Locked :"+ CountLock.ToString(), userId);

//                            if (CountLock>0)
//                            {
//                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVIS0301011E", new String[] { }, "Check Lock Gr", userId);
//                                ErrorFlag = 1;
//                                ErrorBusinessFlag = 1;
//                            }
//                            else
//                            {
//                                //added by FID)Jodi 2024-12-23 
//                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Check Duplicate GR" }, "Check Duplicate GR", userId);
//                                Console.WriteLine("Step Check Duplicate GR");

//                                dto.Param1 = DataStagingInvoice[0].GR_NO;
//                                dto.Param2 = DataStagingInvoice[0].TRANS_TYPE_CD;
//                                dto.Param3 = DataStagingInvoice[0].SUPP_CD;

//                                var checkDuplicateBatch = CSTDSystemMasterHelper.GetValue("CREATE_INVOICE", "CHECK_DUPLICATE_GR_BATCH");

//                                if (checkDuplicateBatch.ToUpper() == "Y")
//                                {
//                                    var DuplicateGrStatus = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.CheckDuplicateGR", dto);

//                                    if (DuplicateGrStatus[0].Result != "SUCCESS")
//                                    {
//                                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD025E", new String[] { DuplicateGrStatus[0].Result }, "Check Duplicate GR", userId);
//                                        ErrorFlag = 1;
//                                        ErrorBusinessFlag = 1;
//                                    }
//                                    else
//                                    {


//                                        if (!string.IsNullOrEmpty(DuplicateGrStatus[0].GR_NO))
//                                        {
//                                            if (DuplicateGrStatus[0].GROUPING_LVL == "H")
//                                            {
//                                                var baseUrl = CSTDSystemMasterHelper.GetValue("0202", "BASE_URL");
//                                                var link = string.Concat(baseUrl, "/Transaction/Invoicing/InvoiceInquiry", "?invno=", DuplicateGrStatus[0].INV_NO, "&transtype=", DataStagingInvoice[0].TRANS_TYPE_CD, "&suppcd=", DataStagingInvoice[0].SUPP_CD);
//                                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD063E", new String[] { DuplicateGrStatus[0].GR_NO, link, DuplicateGrStatus[0].INV_NO }, "Check Duplicate GR", userId);
//                                                ErrorFlag = 1;
//                                                ErrorBusinessFlag = 1;
//                                            }
//                                            else
//                                            {

//                                                var baseUrl = CSTDSystemMasterHelper.GetValue("0202", "BASE_URL");
//                                                var link = string.Concat(baseUrl, "/Transaction/Invoicing/InvoiceInquiry", "?invno=", DuplicateGrStatus[0].INV_NO, "&transtype=", DataStagingInvoice[0].TRANS_TYPE_CD, "&suppcd=", DataStagingInvoice[0].SUPP_CD);
//                                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD064E", new String[] { DuplicateGrStatus[0].GR_NO, DuplicateGrStatus[0].GR_ITEM_NO, link, DuplicateGrStatus[0].INV_NO }, "Check Duplicate GR", userId);
//                                                ErrorFlag = 1;
//                                                ErrorBusinessFlag = 1;
//                                            }
//                                        }
//                                    }
//                                }

//                                if (ErrorFlag == 0) {
//                                    //Check Use QR Flag in Supplier Master
//                                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Check Use QR Flag in Supplier Master" }, "Check Use QR Flag", userId);

//                                    // Step 3. Check Use QR Flag in SUpplier Master
//                                    Console.WriteLine("Step 3.Check user QR Flag");
//                                    var QrFlag = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.CheckQrFlag", dto);

//                                    if (QrFlag[0].Result == "Y")
//                                    {
//                                        //Step 4. Qr Invoice Validate
//                                        Console.WriteLine("Step 4. QR Invoice Validate");
//                                        ErrorFlagQrInvoice = QrValidate(DataStagingInvoice, DataStagingInvoiceDoc, dto, Mode, con, reportBatchName, userId);
//                                        if (ErrorFlagQrInvoice == 1)
//                                        {
//                                            ErrorBusinessFlag = 1;
//                                        }
//                                    }

//                                    //step 8 QR Tax Invoice Validation

//                                    bool SkipStep8 = false;
//                                    if (QrFlag[0].Result == "N" || ErrorFlag == 0)
//                                    {
//                                        Console.WriteLine("Step 8. QR Tax Invoice Validation");
//                                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "QR Tax Invoice Validation" }, "Check QR Tax Invoice ", userId);
//                                        //Check Parameter Tax Number And Tax Code
//                                        string NonPpnTaxCd = CSTDSystemMasterHelper.GetValue("0303", "NON_PPN_TAX_CD");
//                                        if (String.IsNullOrWhiteSpace(DataStagingInvoice[0].TAX_NO) && DataStagingInvoice[0].TAX_CD == NonPpnTaxCd)
//                                        {
//                                            SkipStep8 = true;
//                                        }



//                                        if (ErrorFlag == 0 && SkipStep8 == false)
//                                        {
//                                            CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Read QR Tax Invoice from Tax Invoice File" }, "Read QR Tax Invoice", userId);
//                                            // Read QR Tax Invoice from Tax Invoice File

//                                            string TaxValidateFlag = CSTDSystemMasterHelper.GetValue("0303", "QR_TAX_VALIDATE");
//                                            string CoreTaxValidateFlag = CSTDSystemMasterHelper.GetValue("0303", "CORETAX_VALIDATE");
//                                            var coreTaxLength = Convert.ToInt32(CSTDSystemMasterHelper.GetValueNum("0303", "CORETAX_LENGTH").Replace(".00",""));

//                                            if (DataStagingInvoice[0].TAX_NO.Length != coreTaxLength)
//                                            {
//                                                if (TaxValidateFlag == "1")
//                                                {
//                                                    //if (DataStagingInvoice[0].PO_CATEGORY == "REIMBURSE")
//                                                    //{
//                                                    //    ErrorFlag = ReimburseValidate(DataStagingInvoice, DataStagingInvoiceDoc, dto, Mode, con, reportBatchName, userId);
//                                                    //}
//                                                    //else
//                                                    //{
//                                                    ErrorFlag = TaxValidate(DataStagingInvoice, DataStagingInvoiceDoc, dto, Mode, con, reportBatchName, userId);
//                                                    //}
//                                                }

//                                                if (ErrorFlag == 1)
//                                                {
//                                                    ErrorBusinessFlag = 1;
//                                                }
//                                            }
//                                            else if(CoreTaxValidateFlag == "1")
//                                            {
//                                                ErrorFlag = CoreTaxValidate(userId, con, reportBatchName, Mode, dto, DataStagingInvoice, DataStagingInvoiceDoc);
//                                                if (ErrorFlag == 1)
//                                                {
//                                                    ErrorBusinessFlag = 1;
//                                                }
//                                            }
//                                        }

//                                        if (ErrorFlagQrInvoice == 1)
//                                        {
//                                            ErrorFlag = 1;
//                                        }
//                                    }
//                                }                               

//                                //step 9 Compare With GR IR

//                                string InvoiceSource = DataStagingInvoice[0].INV_SOURCE.ToString();
//                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { Mode }, "Debug 1 Mode", userId);
//                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { InvoiceSource }, "Debug 2 Invoice Source", userId);
//                                if (ErrorFlag == 0)
//                                {
//                                    Console.WriteLine("Step 9.Compare With GRIR");
//                                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Compare With GR IR" }, "Compare With GR IR", userId);
//                                    if (InvoiceSource == "SCREEN")
//                                    {
//                                        if (Mode == "ADD")
//                                        {
//                                            dto.Param1 = DataStagingInvoice[0].GR_NO;
//                                            dto.Param2 = DataStagingInvoice[0].TRANS_TYPE_CD;
//                                            dto.Param3 = DataStagingInvoice[0].SUPP_CD;
//                                            dto.Param4 = DataStagingInvoice[0].INV_NO;
//                                            dto.Param5 = InvoiceSource;
//                                            var TotalAmount = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.GetTotalAmountScreen", dto);

//                                            if (TotalAmount[0].Result != DataStagingInvoice[0].TOTAL_GR_SA)
//                                            {
//                                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVIS0303009E", new String[] { }, "Compare Amount GRIR", userId);
//                                                ErrorFlag = 1;
//                                                ErrorBusinessFlag = 1;
//                                            }
//                                        }

//                                    }
//                                    else if (InvoiceSource == "UPLOAD")
//                                    {
//                                        dto.Param1 = DataStagingInvoice[0].GR_NO;
//                                        dto.Param2 = DataStagingInvoice[0].TRANS_TYPE_CD;
//                                        dto.Param3 = DataStagingInvoice[0].SUPP_CD;
//                                        dto.Param4 = DataStagingInvoice[0].INV_NO;
//                                        dto.Param5 = InvoiceSource;
//                                        var TotalAmount = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.GetTotalAmountScreen", dto);
//                                        if (TotalAmount[0].Result != DataStagingInvoice[0].TOTAL_GR_SA)
//                                        {
//                                            CSTDDBLogUtil.CreateLogDetail(con, processId, "MVIS0303009E", new String[] { }, "Compare Amount GRIR", userId);
//                                            ErrorFlag = 1;
//                                            ErrorBusinessFlag = 1;
//                                        }
//                                    }
//                                }

//                                //step 10 check special approval flag

//                                if (ErrorFlag == 0)
//                                {
//                                    Console.WriteLine("Step 10.Check Special Approval Flag");
//                                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Check Special Approval Flag" }, "Check Special Approval Flag", userId);
//                                    //Get Compliance Check Flag
//                                    dto.Param1 = DataStagingInvoice[0].TRANS_TYPE_CD;
//                                    var ComplianceCheckFlag = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.GetComplianceCheckFlag", dto);
//                                    if (ComplianceCheckFlag[0].Result == "Y")
//                                    {
//                                        //Get Special Approval Flag
//                                        string SpecialApprovalFlag = "";
//                                        if (Mode == "ADD")
//                                        {
//                                            if (InvoiceSource == "SCREEN")
//                                            {
//                                                dto.Param1 = DataStagingInvoice[0].GR_NO;
//                                                dto.Param2 = DataStagingInvoice[0].TRANS_TYPE_CD;
//                                                dto.Param3 = "SCREEN";
//                                                dto.Param4 = "";
//                                                dto.Param5 = "";
//                                                var GetSpecialApprovalFlag = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.GetSpecialApprovalFlag", dto);
//                                                SpecialApprovalFlag = GetSpecialApprovalFlag[0].Result;
//                                            }
//                                            else if (InvoiceSource == "UPLOAD")
//                                            {
//                                                dto.Param1 = "";
//                                                dto.Param2 = DataStagingInvoice[0].TRANS_TYPE_CD;
//                                                dto.Param3 = "UPLOAD";
//                                                dto.Param4 = DataStagingInvoice[0].SUPP_CD;
//                                                dto.Param5 = DataStagingInvoice[0].INV_NO;
//                                                var GetSpecialApprovalFlag = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.GetSpecialApprovalFlag", dto);
//                                                SpecialApprovalFlag = GetSpecialApprovalFlag[0].Result;
//                                            }

//                                            //Map Special Approval Flag Into System Master
//                                            ApprovalLevel = CSTDSystemMasterHelper.GetValue("SPC_APPR_MAPP", SpecialApprovalFlag);
//                                            if (String.IsNullOrEmpty(ApprovalLevel))
//                                            {
//                                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002E", new String[] { "SPC_APPR_MAPP", SpecialApprovalFlag }, "Get Parameter Special Approval", userId);
//                                                ErrorFlag = 1;
//                                            }
//                                        }


//                                    }
//                                    else
//                                    {
//                                        ApprovalLevel = "1";
//                                    }
//                                }




//                                //step 11
//                                // Generate Invoice Header
//                                //SqlTransaction sqlTrans = null;
//                                int IsRollbackAdd = 0;
//                                int IsRollbackEdit = 0;
//                                int IsBackupEdit = 0;
//                                //con.Open();
//                                //sqlTrans = con.BeginTransaction();
//                                if (Mode == "ADD" && ErrorFlag == 0)
//                                {
//                                    IsRollbackAdd = 1;
//                                }
//                                else if (Mode == "EDIT" && ErrorFlag == 0 )
//                                {
//                                    IsBackupEdit = 1;
//                                    IsRollbackEdit = 1;
//                                    dto.Trigger = Mode;
//                                    dto.Param1 = "BACKUP";
//                                    RollBackData(dto);
//                                }

//                                try
//                                {
//                                    bool skipstep12 = false;
//                                    if (ErrorFlag == 0)
//                                    {
//                                        if (Mode.Trim() == "ADD")
//                                        {
//                                            Console.WriteLine("Step 11.Generate Invoice Header");
//                                            CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Insert data into Invoice Header table" }, "Generate Invoice Data", userId);
//                                            dto.Param1 = ApprovalLevel;
//                                            var GenerateInvoiceHeader = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.GenerateInvoiceHeader", dto);
//                                            if (GenerateInvoiceHeader[0].Result != "SUCCESS")
//                                            {
//                                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD025E", new String[] { GenerateInvoiceHeader[0].Result }, "Generate Invoice Header Data", userId);
//                                                ErrorFlag = 1;
//                                                ErrorBusinessFlag = 1;
//                                            }
//                                        }
//                                        else if (Mode.Trim() == "EDIT")
//                                        {
//                                            Console.WriteLine("Step 11.Update Invoice Header");
//                                            CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Update data into Invoice Header table" }, "Update Invoice Data", userId);
//                                            dto.Param1 = DataStagingInvoice[0].INV_NO;
//                                            var UpdateInvoiceHeader = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.UpdateInvoiceHeader", dto);
//                                            if (UpdateInvoiceHeader[0].Result != "SUCCESS")
//                                            {
//                                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD025E", new String[] { UpdateInvoiceHeader[0].Result }, "Update Invoice Header Data", userId);
//                                                ErrorFlag = 1;
//                                                ErrorBusinessFlag = 1;
//                                            }
//                                            skipstep12 = true;
//                                        }
//                                    }

//                                    //step 12
//                                    // Generate Invoice Detail

//                                    if (ErrorFlag == 0 && skipstep12 != true)
//                                    {
//                                        Console.WriteLine("Step 12. Generate Invoice Detail");
//                                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Insert data into Invoice Detail table" }, "Generate Invoice Data", userId);
//                                        dto.Param1 = DataStagingInvoice[0].GR_NO;
//                                        dto.Param2 = DataStagingInvoice[0].INV_NO;
//                                        dto.Param3 = DataStagingInvoice[0].SUPP_CD;
//                                        dto.Param4 = InvoiceSource;
//                                        dto.Param5 = DataStagingInvoice[0].TRANS_TYPE_CD;


//                                        var GenerateInvoiceDetail = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.GenerateInvoiceDetail", dto);
//                                        if (GenerateInvoiceDetail[0].Result != "SUCCESS")
//                                        {
//                                            CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD025E", new String[] { GenerateInvoiceDetail[0].Result }, "Generate Invoice Detail Data", userId);
//                                            ErrorFlag = 1;
//                                            ErrorBusinessFlag = 1;
//                                        }
//                                    }

//                                    //step 13 Generate Invoice Document

//                                    if (ErrorFlag == 0)
//                                    {
//                                        Console.WriteLine("Step 13. Generate Invoice Document");
//                                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Insert Data into Invoice Document table" }, "Generate Invoice Data", userId);
//                                        SupplierCd = DataStagingInvoice[0].SUPP_CD;
//                                        string SupplierCdNew = SupplierCd;
//                                        string SPecialChar = CSTDSystemMasterHelper.GetValue("SUPP_MASTER", "SPECIAL_CHARACTER_DOS");
//                                        string[] CharList = Convert.ToString(SPecialChar).Split(';');
//                                        foreach (string Char in CharList)
//                                        {
//                                            if (Char == SupplierCdNew)
//                                            {
//                                                SupplierCdNew += "_";
//                                                break;
//                                            }
//                                        }

//                                        string InvoiceNo = DataStagingInvoice[0].INV_NO;
//                                        string InvoiceDate = DataStagingInvoice[0].INV_DT; //YYYY-MM-DD default format
//                                        string DefaultPath = CSTDSystemMasterHelper.GetValue("0303", "PATH_DIRECTORY");
//                                        string AdderPath = "";
//                                        string FullPath = "";
//                                        int CountLoop = DataStagingInvoiceDoc.Count;
//                                        string FolderTempAll = "";

//                                        for (int i = 0; i < CountLoop; i++)
//                                        {
//                                            FolderTempAll = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER;
//                                            //CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Folder Delete All Temp :" + FolderTempAll }, "Debug Generate Invoice Doc", userId);
//                                            //CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Loop :" + i.ToString() }, "Debug Generate Invoice Doc", userId);
//                                            if (ErrorFlag == 0)
//                                            {
//                                                //Delete Previous File
//                                                //if (DataStagingInvoiceDoc[i].DOC_ACTION == "UPDATE" || DataStagingInvoiceDoc[i].DOC_ACTION == "DELETE")
//                                                if (DataStagingInvoiceDoc[i].DOC_ACTION == "DELETE")
//                                                {
//                                                    dto.Param1 = InvoiceNo;
//                                                    dto.Param2 = SupplierCd;
//                                                    dto.Param3 = DataStagingInvoiceDoc[i].DOC_TYPE;
//                                                    dto.Param4 = Convert.ToString(DataStagingInvoiceDoc[i].DOC_NEW_NM);
//                                                    var GetInvoiceDoc = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.GetInvoiceDoc", dto);
//                                                    if (GetInvoiceDoc.Count > 0)
//                                                    {
//                                                        if (!String.IsNullOrEmpty(GetInvoiceDoc[0].Result))
//                                                        {
//                                                            if (File.Exists(GetInvoiceDoc[0].Result))
//                                                            {
//                                                                File.Delete(GetInvoiceDoc[0].Result);
//                                                                CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.DeleteFileFromInquiry", dto);
//                                                            }
//                                                        }
//                                                    }


//                                                }

//                                                //Create Destination Directory
//                                                //CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Create Destination Directory" }, "Debug Generate Invoice Doc", userId);
//                                                if (DataStagingInvoiceDoc[i].DOC_ACTION == "UPDATE" || DataStagingInvoiceDoc[i].DOC_ACTION == "INSERT")
//                                                {

//                                                    AdderPath = GetDateValue(InvoiceDate, "YEAR") + "\\" + GetDateValue(InvoiceDate, "MONTH") + "\\" + SupplierCdNew + "\\" + InvoiceNo + "\\" + DataStagingInvoiceDoc[i].DOC_TYPE + "\\";

//                                                    FullPath = DefaultPath + AdderPath;
//                                                    //CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Create Destination Directory :" + FullPath }, "Debug Generate Invoice Doc", userId);
//                                                    if (!Directory.Exists(FullPath))
//                                                    {
//                                                        Directory.CreateDirectory(FullPath);
//                                                    }

//                                                }

//                                                //Copy File
//                                                if (DataStagingInvoiceDoc[i].DOC_ACTION == "UPDATE" || DataStagingInvoiceDoc[i].DOC_ACTION == "INSERT")
//                                                {
//                                                    string SourcePathAndFile = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER + DataStagingInvoiceDoc[i].DOC_NEW_NM;

//                                                    string DocType = DataStagingInvoiceDoc[i].DOC_TYPE;
//                                                    //Modify by fid.ahmad 15-01-2024 handle issue doc with . value
//                                                    if ((DocType == "IN" || DocType == "TX") && Mode != "ADD")
//                                                    {

//                                                        string ExtensionFile = CSTDSystemMasterHelper.GetValue("CREATE_INVOICE", "ATTCH_DOCS_EXT_FILE");
//                                                        bool IsUpdateFile = false;

  
//                                                        string[] ListExtensionFile = ExtensionFile.Split(';');
//                                                        for (int j = 0; j < ListExtensionFile.Count(); j++)
//                                                        {
//                                                            string SingleExtension = "." + ListExtensionFile[j];
//                                                            if (DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER.Contains(SingleExtension))
//                                                            {
//                                                                IsUpdateFile = true;
//                                                                break;
//                                                            }
//                                                        }

//                                                        if (IsUpdateFile == true)
//                                                        {
//                                                            SourcePathAndFile = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER;
//                                                        }
                                                       

//                                                    }


//                                                    dto.Param1 = DataStagingInvoiceDoc[i].DOC_TYPE;
//                                                    var CountFile = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.CountFileInquiry", dto);
//                                                    int CountFileInt = Convert.ToInt32(CountFile[0].Result);


//                                                    // Check Another File IN and TX
//                                                    bool IsAnotherFile = true;
//                                                    if (DataStagingInvoiceDoc[i].DOC_TYPE == "IN" || DataStagingInvoiceDoc[i].DOC_TYPE == "TX")
//                                                    {
//                                                        IsAnotherFile = false;
//                                                    }

//                                                    /*
//                                                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Debug Count File :" + CountFileInt.ToString() }, "Debug Generate Invoice Doc", userId);
//                                                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Debug Mode :" + Mode.ToString() }, "Debug Generate Invoice Doc", userId);
//                                                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Debug IsAnotherFile :" + IsAnotherFile.ToString() }, "Debug Generate Invoice Doc", userId);
//                                                    */

//                                                    if ((CountFileInt > 1 || Mode == "ADD") || IsAnotherFile == true)  //Modify by fid.ahmad 15-01-2024 handle doc exists
//                                                    {
//                                                        string StatusCopy = DirectoryCopy(SourcePathAndFile, FullPath, true, DataStagingInvoiceDoc[i].DOC_NEW_NM);

//                                                        /*
//                                                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Source Destination Directory :" + SourcePathAndFile + " and status copy :" + StatusCopy }, "Debug Generate Invoice Doc", userId);
//                                                        */

//                                                        if (StatusCopy == "SUCCESS")
//                                                        {
//                                                            //File.Delete(SourcePathAndFile);

//                                                        }
//                                                        else
//                                                        {
//                                                            CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD025E", new String[] { StatusCopy }, "Copy File Invoice", userId);
//                                                            ErrorFlag = 1;
//                                                        }
//                                                    }
                                                    
                                                        

//                                                }

//                                                //Generate Invoice Document
//                                                if (ErrorFlag == 0)
//                                                {
//                                                    //CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "insert into to tb r doc" }, "Debug Generate Invoice Doc", userId);
//                                                    if (DataStagingInvoiceDoc[i].DOC_ACTION == "INSERT")
//                                                    {
//                                                        dto.Doc_InvNo = InvoiceNo;
//                                                        dto.Doc_SuppCd = SupplierCd;
//                                                        dto.Doc_DocType = DataStagingInvoiceDoc[i].DOC_TYPE;
//                                                        dto.Doc_DocSeq = DataStagingInvoiceDoc[i].DOC_SEQ;
//                                                        dto.Doc_GrNo = DataStagingInvoice[0].GR_NO;
//                                                        dto.Doc_TransTypeCd = DataStagingInvoice[0].TRANS_TYPE_CD;
//                                                        dto.Doc_DocFilePath = FullPath + DataStagingInvoiceDoc[i].DOC_NEW_NM;
//                                                        dto.Doc_OriFileNm = DataStagingInvoiceDoc[i].DOC_ORI_NM;
//                                                        dto.Doc_FileNm = DataStagingInvoiceDoc[i].DOC_NEW_NM;
//                                                        dto.Doc_UserId = userId;

//                                                        /*
//                                                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "dto.Doc_InvNo :" + dto.Doc_InvNo }, "Debug Param Invoice Doc", userId);
//                                                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "dto.Doc_SuppCd :" + dto.Doc_SuppCd }, "Debug Param Invoice Doc", userId);
//                                                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "dto.Doc_DocType :" + dto.Doc_DocType }, "Debug Param Invoice Doc", userId);
//                                                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "dto.Doc_DocSeq :" + dto.Doc_DocSeq.ToString() }, "Debug Param Invoice Doc", userId);
//                                                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "dto.Doc_GrNo :" + dto.Doc_GrNo }, "Debug Param Invoice Doc", userId);
//                                                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "dto.Doc_TransTypeCd :" + dto.Doc_TransTypeCd }, "Debug Param Invoice Doc", userId);
//                                                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "dto.Doc_OriFileNm :" + dto.Doc_OriFileNm }, "Debug Param Invoice Doc", userId);
//                                                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "dto.Doc_DocFilePath :" + dto.Doc_DocFilePath }, "Debug Param Invoice Doc", userId);
//                                                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "dto.Doc_FileNm :" + dto.Doc_FileNm }, "Debug Param Invoice Doc", userId);
//                                                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "dto.Doc_UserId :" + dto.Doc_UserId }, "Debug Param Invoice Doc", userId);
//                                                        */

//                                                        var GenerateInvoiceDocument = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.GenerateInvoiceDocument", dto);
//                                                        //CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Result insert doc" + GenerateInvoiceDocument[0].Result }, "Debug Param Invoice Doc  Action insert", userId);
//                                                        if (GenerateInvoiceDocument[0].Result != "SUCCESS")
//                                                        {
//                                                            CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD025E", new String[] { GenerateInvoiceDocument[0].Result }, "Generate Invoice Document Data", userId);
//                                                            ErrorFlag = 1;
//                                                            ErrorBusinessFlag = 1;
//                                                        }
//                                                    }
//                                                    //remark because this case handled on sp save invoice (inquiry)
//                                                    /*
//                                                    if (DataStagingInvoiceDoc[i].DOC_ACTION == "UPDATE")
//                                                    {
//                                                        dto.Doc_InvNo = InvoiceNo;
//                                                        dto.Doc_SuppCd = SupplierCd;
//                                                        dto.Doc_DocType = DataStagingInvoiceDoc[i].DOC_TYPE;

//                                                        dto.Doc_DocFilePath = FullPath + DataStagingInvoiceDoc[i].DOC_NEW_NM;
//                                                        dto.Doc_OriFileNm = DataStagingInvoiceDoc[i].DOC_ORI_NM;
//                                                        dto.Doc_FileNm = DataStagingInvoiceDoc[i].DOC_NEW_NM;
//                                                        dto.Doc_UserId = userId;

//                                                        var GenerateInvoiceDocument = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.UpdateInvoiceDocument", dto);
//                                                        if (GenerateInvoiceDocument[0].Result != "SUCCESS")
//                                                        {
//                                                            CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD025E", new String[] { GenerateInvoiceDocument[0].Result }, "Update Invoice Document Data", userId);
//                                                            ErrorFlag = 1;
//                                                            ErrorBusinessFlag = 1;
//                                                        }
//                                                    }
//                                                    */

//                                                    if (DataStagingInvoiceDoc[i].DOC_ACTION == "UPDATE")
//                                                    {
//                                                        dto.Doc_InvNo = InvoiceNo;
//                                                        dto.Doc_SuppCd = SupplierCd;
//                                                        dto.Doc_DocType = DataStagingInvoiceDoc[i].DOC_TYPE;
//                                                        dto.Doc_DocSeq = DataStagingInvoiceDoc[i].DOC_SEQ;
//                                                        dto.Doc_GrNo = DataStagingInvoice[0].GR_NO;
//                                                        dto.Doc_TransTypeCd = DataStagingInvoice[0].TRANS_TYPE_CD;
//                                                        dto.Doc_DocFilePath = FullPath + DataStagingInvoiceDoc[i].DOC_NEW_NM;
//                                                        dto.Doc_OriFileNm = DataStagingInvoiceDoc[i].DOC_ORI_NM;
//                                                        dto.Doc_FileNm = DataStagingInvoiceDoc[i].DOC_NEW_NM;
//                                                        dto.Doc_UserId = userId;
//                                                        dto.Trigger = "INQUIRY";
//                                                        var GenerateInvoiceDocument = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.GenerateInvoiceDocument", dto);
//                                                        //CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Result insert doc" + GenerateInvoiceDocument[0].Result }, "Debug Param Invoice Doc Action Update", userId);
//                                                        if (GenerateInvoiceDocument[0].Result != "SUCCESS")
//                                                        {
//                                                            CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD025E", new String[] { GenerateInvoiceDocument[0].Result }, "Generate Invoice Document Data", userId);
//                                                            ErrorFlag = 1;
//                                                            ErrorBusinessFlag = 1;
//                                                        }
//                                                    }
//                                                }
//                                            }

//                                        }

//                                        //Directory.Delete(FolderTempAll);

//                                        string path = FolderTempAll;
//                                        string destination = CSTDSystemMasterHelper.GetValue("0303", "PATH_DIRECTORY_CLEARING");
//                                        string pathbackup = path + "\\" + "backup";
//                                        if (Directory.Exists(path))
//                                        {
//                                            if (Directory.Exists(destination))
//                                            {
//                                                //Directory.Delete(destinationdirectory);
//                                                Directory.Move(destination, pathbackup + DateTime.Now.ToString("_MMMdd_yyyy"));
//                                                Directory.Move(path, destination);
//                                                pathbackup = destination + "\\" + "backup" + DateTime.Now.ToString("_MMMdd_yyyy");
//                                                if (Directory.Exists(pathbackup))
//                                                {
//                                                    Directory.Delete(pathbackup, true);
//                                                }

//                                            }
//                                            else
//                                            {
//                                                Directory.Move(path, destination);
//                                            }
//                                        }

//                                    }


//                                    if (Mode == "ADD")
//                                    {
//                                        //Step 14 Update GR Status
//                                        if (ErrorFlag == 0)
//                                        {
//                                            Console.WriteLine("Step 13. Update GR Status");
//                                            CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Update Invoice Status in GR IR table" }, "Update GR Status", userId);
//                                            dto.Param1 = DataStagingInvoice[0].GR_NO;
//                                            dto.Param2 = DataStagingInvoice[0].TRANS_TYPE_CD;
//                                            dto.Param3 = InvoiceSource;
//                                            dto.Param4 = DataStagingInvoice[0].SUPP_CD;
//                                            //Mode Screen and Upload In Same Sp, Divide by type invoice source
//                                            var UpdateGrStatus = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.UpdateGrStatus", dto);
//                                            if (UpdateGrStatus[0].Result != "SUCCESS")
//                                            {
//                                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD025E", new String[] { UpdateGrStatus[0].Result }, "Update GR Status", userId);
//                                                ErrorFlag = 1;
//                                                ErrorBusinessFlag = 1;

//                                                IsRollbackAdd = 1;
//                                            }

//                                        }

//                                        //step 15 Update Efb FLag
//                                        if (ErrorFlag == 0)
//                                        {
//                                            Console.WriteLine("Step 14. Update Efb Flag");
//                                            CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Update Used Flag in VAT In Header Data" }, "Update EFB Data", userId);
//                                            string LinkedServer = CSTDSystemMasterHelper.GetValue("LINKED_SERVER", "EFB");
//                                            string Catalog = CSTDSystemMasterHelper.GetValue("CATALOG", "EFB");
//                                            dto.Param1 = LinkedServer;
//                                            dto.Param2 = Catalog;
//                                            dto.Param3 = DataStagingInvoice[0].TAX_NO;
//                                            var UpdateEfbFlag = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.UpdateEfbFlag", dto);
//                                            if (UpdateEfbFlag[0].Result != "SUCCESS")
//                                            {
//                                                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD025E", new String[] { UpdateEfbFlag[0].Result }, "Update EFB Data", userId);
//                                                ErrorFlag = 1;
//                                                ErrorBusinessFlag = 1;
//                                            }

//                                        }
//                                    }

//                                }
//                                catch (Exception e)
//                                {
//                                    ErrorFlag = 1;
//                                    ProcessSts = "2";
//                                    Console.WriteLine("ERROR CATCH :" + e.Message);
//                                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD025E", new String[] { e.Message }, "Error Catch Transaction ", userId);
//                                }





//                                //step 17 Create Log End And Update Log Header
//                                Console.WriteLine("Step 17. Create Log End And Update Log Header");


//                                dto.Param1 = DataStagingInvoice[0].INV_NO;
//                                dto.Param2 = DataStagingInvoice[0].SUPP_CD;
//                                if (ErrorFlag == 0)
//                                {
//                                    //Delete Staging
//                                    ProcessSts = "0";
//                                    dto.Param4 = ProcessSts;
//                                    dto.Param3 = "SUCCESS";
//                                    CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.DeleteStaging", dto);
//                                    //CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD004I", new String[] { reportBatchName }, "End Process", userId);

//                                    CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.UpdateInvLog", dto);
//                                    //sqlTrans.Commit();
//                                }
//                                else
//                                {
//                                    //CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD003I", new String[] { reportBatchName }, "End Process", userId);
//                                    dto.Param3 = "ERROR";
//                                    ProcessSts = "2";
//                                    dto.Param4 = ProcessSts;
//                                    CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.UpdateInvLog", dto);

//                                    CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.UpdateLockFlagGr", dto);
//                                    if (Mode == "ADD" && IsRollbackAdd == 1)
//                                    {
//                                        dto.Trigger = Mode;
//                                        dto.Param1 = "ROLLBACK";
//                                        RollBackData(dto);
//                                    }
//                                    else if (IsRollbackEdit == 1 && IsBackupEdit == 1 && Mode == "EDIT")
//                                    {
//                                        dto.Trigger = Mode;
//                                        dto.Param1 = "ROLLBACK";
//                                        RollBackData(dto);
//                                    }

//                                }



//                                if (con != null)
//                                {
//                                    con.Close();
//                                }
//                            }

//                        }
                       


//                    }

//                    //step 16 Release Lock
//                    Console.WriteLine("Step 16. Release Lock");
//                    CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Delete data from lock table" }, "Release Lock", userId);
//                    CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.ReleaseLock", dto);


//                    //step 17 Create Log End And Update Log Header
//                    Console.WriteLine("Step 17. Create Log End And Update Log Header");

//                    if (ErrorFlag == 0)
//                    {
//                        ProcessSts = "0";
//                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD004I", new String[] { reportBatchName }, "End Process", userId);
//                        CSTDDBLogUtil.CreateEndLog(con, reportBatchName,processId, ProcessSts, userId);
                        
//                    }
//                    else
//                    {
//                        if (ErrorBusinessFlag ==1 )
//                        {
//                            ProcessSts = "1";
//                        }
//                        else
//                        {
//                            ProcessSts = "2";
//                        }
//                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Delete data from lock table" }, "Release Lock", userId);
//                        dto.ProcessId = Int32.Parse(processId);
//                        dto.UserId = userId;
//                        dto.FunctionId = FunctionID;
//                        dto.SupplierCd = SupplierCd;
//                        dto.TransactionType = TransactionType;
//                        dto.GrNumber = GrNumber;
//                        dto.InvNumber = InvNumber;

//                        CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.ReleaseLock", dto);
//                        CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.UpdateLockFlagGr", dto);

//                        dto.Param1 = InvNumber;
//                        dto.Param2 = SupplierCd;
//                        dto.Param3 = "ERROR";
//                        dto.Param4 = ProcessSts;
//                        CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.UpdateInvLog", dto);
//                        CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD003I", new String[] { reportBatchName }, "End Process", userId);
//                        CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, ProcessSts, userId);
                        

//                    }
//                }


//            }
//            catch (Exception e)
//            {
//                string MessageError = e.Message;
//                Console.WriteLine("ERROR CATCH :" + MessageError);
//                if (MessageError.Contains("The underlying connection was closed"))
//                {
//                    MessageError = "Connection to the DJP server is lost. Please try again periodically.";
//                }
//                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD025E", new String[] { MessageError }, "Error Catch", userId);
//                //step 16 Release Lock
//                Console.WriteLine("Step 16. Release Lock");
//                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD002I", new String[] { "Delete data from lock table" }, "Release Lock", userId);
//                InvoiceVerificationDTO dto = new InvoiceVerificationDTO();
//                dto.ProcessId = Int32.Parse(processId);
//                dto.UserId = userId;
//                dto.FunctionId = FunctionID;
//                dto.SupplierCd = SupplierCd;
//                dto.TransactionType = TransactionType;
//                dto.GrNumber = GrNumber;
//                dto.InvNumber = InvNumber;

//                CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.ReleaseLock", dto);
//                CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.UpdateLockFlagGr", dto);

//                ProcessSts = "2";

//                dto.Param1 = InvNumber;
//                dto.Param2 = SupplierCd;
//                dto.Param3 = "ERROR";
//                dto.Param4 = ProcessSts;
//                CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.UpdateInvLog", dto);

//                CSTDDBLogUtil.CreateLogDetail(con, processId, "MVISSTD003I", new String[] { reportBatchName }, "End Process", userId);
//                CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, ProcessSts, userId);
//            }
//            finally
//            {
//                if (con != null)
//                {
//                    //CSTDDBLogUtil.CreateEndLog(con, reportBatchName, processId, ProcessSts, "");
//                    con.Close();
//                }
//            }
//            return result;
//        }

//        private int CoreTaxValidate(string userId, SqlConnection con, string reportBatchName, string Mode, InvoiceVerificationDTO dto, IList<InvoiceVerificationDTO> DataStagingInvoice, IList<InvoiceVerificationDTO> DataStagingInvoiceDoc)
//        {
//            string FilePath = "";
//            string FileName = "";
//            string SupplierCd = "";

//            for (int i = 0; i < DataStagingInvoiceDoc.Count; i++)
//            {
//                if (DataStagingInvoiceDoc[i].DOC_TYPE == "TX" && (DataStagingInvoiceDoc[i].DOC_ACTION == "INSERT" || DataStagingInvoiceDoc[i].DOC_ACTION == "UPDATE"))
//                {
//                    if (Mode == "ADD")
//                    {
//                        FilePath = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER + DataStagingInvoiceDoc[i].DOC_NEW_NM;
//                    }
//                    else
//                    {
//                        dto.Param1 = "TX";
//                        var CountFile = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.CountFileInquiry", dto);
//                        int CountFileInt = Convert.ToInt32(CountFile[0].Result);
//                        if (CountFileInt > 1)
//                        {
//                            FilePath = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER + DataStagingInvoiceDoc[i].DOC_NEW_NM;
//                        }
//                        else
//                        {
//                            FilePath = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER;
//                        }
//                    }
//                    FileName = DataStagingInvoiceDoc[i].DOC_NEW_NM.ToLower();
//                    return ConvertDecodeCoreTax(FilePath, FileName, con, dto, DataStagingInvoice, userId,reportBatchName,Mode, DataStagingInvoiceDoc);
//                }
//            }

//            CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVISSTD025E", new String[] { "Can't Find Directory Upload Folder Based On Staging" }, "Get File Tax Invoice", userId);
//            return 1;
//        }
//        static int Dpi = 400;
//        private int ConvertDecodeCoreTax(string folderPath, string fileName,SqlConnection con, InvoiceVerificationDTO dto, IList<InvoiceVerificationDTO> DataStagingInvoice,string UserId,string reportBatchName, string Mode, IList<InvoiceVerificationDTO> DataStagingInvoiceDoc)
//        {
//            string resultConvert = "";
//            string ResultDecode = "";
//            //Load a PDF
//            PdfDocument doc = new PdfDocument();
//            doc.LoadFromFile(folderPath);

//            using (var rasterizer = new GhostscriptRasterizer())
//            {
//                rasterizer.Open(folderPath);

//                for (int i = doc.Pages.Count; i > 0; i--) {
//                    using (Image image = rasterizer.GetPage(Dpi, i))
//                    {
//                        //float zoomFactor = 10.0f;

//                        int newWidth = (int)(image.Width);
//                        int newHeight = (int)(image.Height);

//                        using (Bitmap zoomedBitmap = new Bitmap(newWidth, newHeight))
//                        {
//                            using (Graphics g = Graphics.FromImage(zoomedBitmap))
//                            {
//                                // Set quality settings for better output
//                                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
//                                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
//                                Rectangle cropRect = new Rectangle(new System.Drawing.Point(0, 0), new System.Drawing.Size((int)(image.Width / 2), newHeight));
//                                Bitmap target = new Bitmap(cropRect.Width, cropRect.Height);
//                                // Draw the original image onto the new Bitmap, scaled to the new size
//                                g.DrawImage(image, cropRect, new Rectangle(0, 0, target.Width, target.Height), GraphicsUnit.Pixel);
//                                string imagePathOutput = folderPath.Replace(".pdf", ".jpg");
//                                zoomedBitmap.Save(imagePathOutput, System.Drawing.Imaging.ImageFormat.Jpeg);
//                                resultConvert = imagePathOutput;
//                            }

//                            if (!string.IsNullOrEmpty(resultConvert))
//                            {
//                                using (var bitmap = (Bitmap)Image.FromFile(resultConvert))
//                                {
//                                    ResultDecode = DecodeQrCoreTax(bitmap, false, new List<BarcodeFormat> { BarcodeFormat.QR_CODE });
//                                }

//                                if (!string.IsNullOrEmpty(ResultDecode))
//                                    break;
//                            }
//                        }
//                    }
//                }
                   
//                rasterizer.Close();
//            }
//            doc.Close();

//            if (!string.IsNullOrEmpty(ResultDecode))
//            {
//                if (!ResultDecode.Contains("#")) {
//                    return TaxValidate(DataStagingInvoice, DataStagingInvoiceDoc, dto, Mode, con, reportBatchName, UserId);
//                    //CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303012E", new String[] { "QR Code Tax Invoice" }, "Read QR Tax Invoice", UserId);
//                    //return 1;
//                }

//                var NPWPTMMIN = CSTDSystemMasterHelper.GetValue("TMMIN", "NPWP");

//                string[] Data = ResultDecode.Split('#');

//                int index = Array.IndexOf(Data, NPWPTMMIN);

//                //Get Value Next to TMMIN NPWP
//                string TaxNumber = Data[index + 1];

//                if (TaxNumber != DataStagingInvoice[0].TAX_NO)
//                {
//                    CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303013E", new String[] { "Tax Number", TaxNumber, DataStagingInvoice[0].TAX_NO }, "Read QR Tax Invoice", UserId);
//                    return 1;
//                }
//            }
//            else
//            {
//                CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303006E", new String[] { "Error Read Tax Qr" }, "Read QR Tax Invoice", UserId);
//                return 1;
//            }

//            return 0;
//        }

//        private static string DecodeQrCoreTax(Bitmap bitmap, bool tryMultipleBarcodes, IList<BarcodeFormat> possibleFormats)
//        {
//            string result = "";
//            try
//            {
//                BarcodeReader barcodeReader = new BarcodeReader();
//                var previousFormats = barcodeReader.Options.PossibleFormats;

//                if (possibleFormats != null)
//                    barcodeReader.Options.PossibleFormats = possibleFormats;

//                barcodeReader.Options.TryHarder = true;
//                barcodeReader.TryInverted = true;
//                barcodeReader.AutoRotate = true;


//                ZXing.Result[] resultqr = barcodeReader.DecodeMultiple(bitmap);

//                if (resultqr != null)
//                {
//                    return resultqr[0].Text;
//                }
//                else
//                {
//                    return "";
//                }

//            }
//            catch (Exception ex)
//            {
//                return ex.Message;
//            }
//        }

//        private int ReimburseValidate(IList<InvoiceVerificationDTO> DataStagingInvoice, IList<InvoiceVerificationDTO> DataStagingInvoiceDoc, InvoiceVerificationDTO dto, string Mode, SqlConnection con, string reportBatchName, string userId)
//        {
//            string FilePath = "";
//            string FileName = "";
//            string SupplierCd = "";

//            if (Mode == "ADD")
//            {
//                FilePath = DataStagingInvoiceDoc[1].DOC_TEMP_FOLDER + DataStagingInvoiceDoc[1].DOC_NEW_NM;
//            }
//            else
//            {
//                dto.Param1 = "TX";
//                var CountFile = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.CountFileInquiry", dto);
//                int CountFileInt = Convert.ToInt32(CountFile[0].Result);
//                if (CountFileInt > 1)
//                {
//                    FilePath = DataStagingInvoiceDoc[1].DOC_TEMP_FOLDER + DataStagingInvoiceDoc[1].DOC_NEW_NM;
//                }
//                else
//                {
//                    FilePath = DataStagingInvoiceDoc[1].DOC_TEMP_FOLDER;
//                }
//            }
//            FileName = DataStagingInvoiceDoc[1].DOC_NEW_NM.ToLower();
//            SupplierCd = DataStagingInvoice[0].SUPP_CD;
//            string FilePathJpg = ConvertPdfToJpg(FilePath, FileName, SupplierCd, "TX");
//            string ResultDecode = DecodeTaxReimburse(FilePathJpg, dto, con, reportBatchName, userId);

//            var urlEfaktur = CSTDSystemMasterHelper.GetValue("0303", "URL_EFAKTUR");

//            if (ResultDecode.Contains(urlEfaktur))
//            {
//                return TaxValidate(DataStagingInvoice, DataStagingInvoiceDoc, dto, Mode, con, reportBatchName, userId);
//            }
//            else
//            {
//                return 0;
//            }
//        }

//        public void RollBackData(InvoiceVerificationDTO dto)
//        {
//            CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.RollBackData", dto);
//        }


//        private static string DirectoryCopy(string sourceDirName, string destDirName, bool copySubDirs, string OriFileName)
//        {
//            string Result = "SUCCESS";
//            // Get the subdirectories for the specified directory.
//            DirectoryInfo dir = new DirectoryInfo(sourceDirName);
//            try
//            {

//                if (File.Exists(sourceDirName))
//                {
//                    if (!Directory.Exists(destDirName))
//                    {
//                        Directory.CreateDirectory(destDirName);
//                    }

//                    File.Copy(sourceDirName, destDirName + OriFileName, true);
//                    //File.Move(sourceDirName, destDirName);
//                }
//                else
//                {
//                    Console.WriteLine("Source directory does not exist or could not be found: "
//                         + sourceDirName);
//                    Result = "Source directory does not exist or could not be found: "
//                        + sourceDirName;
//                }
//                /*
//                 if (!dir.Exists)
//                 {
//                     Console.WriteLine("Source directory does not exist or could not be found: "
//                         + sourceDirName);
//                     Result = "Source directory does not exist or could not be found: "
//                         + sourceDirName;

//                 }
//                 else
//                 {
//                     DirectoryInfo[] dirs = dir.GetDirectories();
//                     // If the destination directory doesn't exist, create it.
//                     if (!Directory.Exists(destDirName))
//                     {
//                         Directory.CreateDirectory(destDirName);
//                     }

//                     // Get the files in the directory and copy them to the new location.
//                     FileInfo[] files = dir.GetFiles();
//                     foreach (FileInfo file in files)
//                     {
//                         string temppath = Path.Combine(destDirName, file.Name);
//                         file.CopyTo(temppath, false);
//                     }

//                     // If copying subdirectories, copy them and their contents to new location.
//                     if (copySubDirs)
//                     {
//                         foreach (DirectoryInfo subdir in dirs)
//                         {
//                             string temppath = Path.Combine(destDirName, subdir.Name);
//                             DirectoryCopy(subdir.FullName, temppath, copySubDirs);
//                         }
//                     }
//                 }
//                 */
//            }
//            catch (Exception ex)
//            {

//                Result = ex.ToString();
//            }
           
//            return Result;
         

//        }

//        public string GetDateValue(string Date,string Type)
//        {
//            string Result = "";
//            string [] DateArray = Date.Split('-');
//            if (Type == "YEAR")
//            {
//                if (DateArray.Count() > 0)
//                {
//                    Result = DateArray[0].ToString();
//                }
//            }
//            else if (Type == "MONTH")
//            {
//                if (DateArray.Count() > 1)
//                {
//                    Result = DateArray[1].ToString();
//                }
//            }
//            else if (Type == "DAY")
//            {
//                if (DateArray.Count() > 2)
//                {
//                    Result = DateArray[2].ToString();
//                }

//            }

//            return Result;
//        }

      
//        public int QrValidate(IList<InvoiceVerificationDTO> DataStagingInvoice, IList<InvoiceVerificationDTO> DataStagingInvoiceDoc, InvoiceVerificationDTO dto, string Mode, SqlConnection con, string reportBatchName, string UserId)
//        {
//            CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVISSTD002I", new String[] { "Read and Decrypt QR from Uploaded Invoice File" }, "Read QR Invoice", UserId);
//            int IsError = 0;
//            string FilePath ="";
//            string FileName = "";
//            string SupplierCd = "";
//            string result = "";
//            for (int i = 0; i < DataStagingInvoiceDoc.Count; i++)
//            {
//                if (DataStagingInvoiceDoc[i].DOC_TYPE== "IN" && (DataStagingInvoiceDoc[i].DOC_ACTION == "INSERT" || DataStagingInvoiceDoc[i].DOC_ACTION == "UPDATE"))
//	            {
//                    //FilePath = DataStagingInvoiceDoc[0].DOC_TEMP_FOLDER + "//" + DataStagingInvoiceDoc[0].DOC_NEW_NM;
//                    if (Mode== "ADD")
//                    {
//                        FilePath = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER + DataStagingInvoiceDoc[i].DOC_NEW_NM;
//                    }
//                    else
//                    {
//                        // modify by fid.ahmad 05-12-2023
//                        /*
//                        FilePath = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER;
//                        if (!FilePath.Contains(".") || Mode == "EDIT") 
//                        {
//                            FilePath = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER + DataStagingInvoiceDoc[i].DOC_NEW_NM;
//                        }
//                        */
     
//                        dto.Param1 = "IN";
//                        var CountFile = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.CountFileInquiry", dto);
//                        int CountFileInt = Convert.ToInt32(CountFile[0].Result);
//                        if (CountFileInt > 1)
//                        {
//                            FilePath = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER + DataStagingInvoiceDoc[i].DOC_NEW_NM;
//                        }
//                        else
//                        {
//                            FilePath = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER;
//                        }


//                    }

//                    FileName = DataStagingInvoiceDoc[i].DOC_NEW_NM.ToLower();
//                    SupplierCd = DataStagingInvoice[0].SUPP_CD;
//                    break;
//	            }
                
//            }

//            if (String.IsNullOrWhiteSpace(FilePath))
//            {
//                CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVISSTD025E", new String[] { "Can't Find Directory Upload Folder Based On Staging" }, "Get File Invoice", UserId);
//                IsError = 1;
//            }
//            //else
//            //{
//            //    if (!Directory.Exists(FilePath))
//            //    {
//            //        CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVISSTD025E", new String[] { "Can't Find Directory Upload Folder" }, "Get File Invoice", UserId);
//            //        IsError = 1;
//            //    }
//            //}

           

//            if (IsError == 0)
//            {
//                string FilePathJpg = "";
//                string PrivateKey = DataStagingInvoice[0].PRIVATE_KEY;
//                if (FileName.Contains(".pdf"))
//                {
//                    FilePathJpg = ConvertPdfToJpg(FilePath, FileName, SupplierCd, "IN");
//                }
//                else
//                {
//                    FilePathJpg = FilePath;
//                }
               
//                string ResultDecode = DecodeEncryptQr(FilePathJpg, PrivateKey, dto, con, reportBatchName, UserId);



//                if (ResultDecode.Contains("Qr Code Not Found"))
//                {
//                    //string FilePathPng= ConvertPdfToPng(FilePath, FileName); // Convert to format PNG
//                    string FilePathPng = FilePathJpg;
//                    ResultDecode = ReadQrImagePng(FilePathPng, con,dto.ProcessId.ToString(), UserId);

//                    if (!ResultDecode.Contains("Error"))
//                    {
//                        string decryptTrue = DecryptString(PrivateKey, ResultDecode);
//                        ResultDecode = ResultDecode + ";" + decryptTrue;
//                    }
                    
//                }

//                if (String.IsNullOrWhiteSpace(ResultDecode))
//                {
//                    result = "Error Encrypt Qr";
//                }
//                else if (ResultDecode.Contains("Private Key"))
//                {
//                    //Private Key Invalid;
//                    CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303011E", new String[] { PrivateKey }, "Read QR Invoice", UserId);
//                    IsError = 1;
//                }
//                /*else if (ResultDecode.Contains("Error") && !ResultDecode.Contains("Qr Code Not Found"))
//                {
//                    //Error Page Not Found;
//                    CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVISSTD025E", new String[] { ResultDecode }, "Read QR Invoice", UserId);

//                    IsError = 1;
//                }*/
//                else if (ResultDecode.Contains("Error") && ResultDecode.Contains("Qr Code Not Found"))
//                {
//                    //Error Page Not Found;
//                    CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVISSTD025E", new String[] { ResultDecode }, "Read QR Invoice", UserId);
//                    IsError = 1;
//                }
//                else if (ResultDecode.Contains("Error"))
//                {
//                    //Error;
//                    CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVISSTD025E", new String[] { ResultDecode }, "Read QR Invoice", UserId);
//                    IsError = 1;
//                }
//                else
//                {
//                    string[] ResultDecodeArray = ResultDecode.Split(';');
//                    result = ResultDecodeArray[1];

//                    //Check Delimiter Data
//                    string[] SplitQRValue = result.Split('|');
//                    if (SplitQRValue.Count() != 6)
//                    {
//                        CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303003E", new String[] { PrivateKey }, "Read QR Invoice", UserId);
//                        IsError = 1;
//                    }
//                    else
//                    {
//                        //Step 5 & 6
//                        bool SkipStep7and8 = false;
//                        int IsErrorQrAmount = 0;
//                        IsError = CompareQrWithInputStepA(DataStagingInvoice, SplitQRValue, dto, con, reportBatchName, UserId);
//                        if (IsError == 0)
//                        {

//                            IsErrorQrAmount = CompareQrWithInputStepB(DataStagingInvoice, SplitQRValue, dto, con, reportBatchName, UserId);
//                        }
//                        else
//                        {
//                            SkipStep7and8 = true;
//                        }

//                        if (IsErrorQrAmount == 1 && SkipStep7and8 == false)
//                        {
//                            //Check Parameter Tax Number and Tax Code
//                            string NonPpnTaxCd = CSTDSystemMasterHelper.GetValue("0303", "NON_PPN_TAX_CD");
//                            if (String.IsNullOrEmpty(DataStagingInvoice[0].TAX_NO)  &&  (DataStagingInvoice[0].TAX_CD == NonPpnTaxCd))
//                            {
//                                CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303004E", new String[] { DataStagingInvoice[0].TAX_AMT_BASE + "/" + DataStagingInvoice[0].TAX_AMT + "/" + DataStagingInvoice[0].TTL_INV_AMT, DataStagingInvoice[0].TAX_CD, NonPpnTaxCd }, "Read QR Invoice", UserId);
//                                IsError = 1;

//                            }
//                            else
//                            {
//                                //step 7 Check By Pass Flag
//                                Console.WriteLine("Step 7. Check By Pas Flag");
//                                if (IsErrorQrAmount == 1 && SkipStep7and8 == false)
//                                {
//                                    string LinkedServer = CSTDSystemMasterHelper.GetValue("LINKED_SERVER", "EFB");
//                                    string Catalog = CSTDSystemMasterHelper.GetValue("CATALOG", "EFB");
//                                    dto.Param1 = LinkedServer;
//                                    dto.Param2 = Catalog;
//                                    dto.Param3 = DataStagingInvoice[0].TAX_NO;
//                                    var GetByPassFlag = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.GetByPassFlag", dto);


//                                    if (GetByPassFlag.Count() == 0)
//                                    {
//                                        CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVISSTD025E", new String[] { "By Pass Flag in TB R VAT IN H was not exists" }, "Error Catch", UserId);
//                                        IsError = 1;
//                                    }
//                                    else
//                                    {
//                                        CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVISSTD002I", new String[] { "Bypass Flag :" + GetByPassFlag[0].Result }, "ByPass Flag", UserId);
//                                        if (GetByPassFlag[0].Result != "Y")
//                                        {
//                                            if (String.IsNullOrEmpty(DataStagingInvoice[0].TAX_AMT))
//                                            {
//                                                DataStagingInvoice[0].TAX_AMT = "0";
//                                            }

//                                            if (DataStagingInvoice[0].EXPIRED_VAT_FLAG == "Y" && (DataStagingInvoice[0].TAX_AMT == "0" || DataStagingInvoice[0].TAX_AMT == "0.00"))
//                                            {
//                                                IsError = 0;
//                                            }
//                                            else
//                                            {
//                                                CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303005E", new String[] { }, "Check By Pass Flag", UserId);
//                                                IsError = 1;
//                                            }
//                                        }
//                                    }


//                                }
//                            }

//                        }

                      
                        


//                    }
//                }
//            }
          
            

//            return IsError;

//        }

//        public int TaxValidate(IList<InvoiceVerificationDTO> DataStagingInvoice, IList<InvoiceVerificationDTO> DataStagingInvoiceDoc, InvoiceVerificationDTO dto, string Mode, SqlConnection con, string reportBatchName, string UserId)
//        {
//            int IsError = 0;
//            string FilePath = "";
//            string FileName = "";
//            string SupplierCd = "";
//            string result = "";
//            for (int i = 0; i < DataStagingInvoiceDoc.Count; i++)
//            {
//                if (DataStagingInvoiceDoc[i].DOC_TYPE == "TX" && (DataStagingInvoiceDoc[i].DOC_ACTION == "INSERT" || DataStagingInvoiceDoc[i].DOC_ACTION == "UPDATE"))
//                {
//                    //FilePath = DataStagingInvoiceDoc[0].DOC_TEMP_FOLDER + "//" + DataStagingInvoiceDoc[0].DOC_NEW_NM;
//                    if (Mode == "ADD")
//                    {
//                        FilePath = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER + DataStagingInvoiceDoc[i].DOC_NEW_NM;
//                    }
//                    else
//                    {
//                        // modify by fid.ahmad 05-12-2023
//                        /*
//                        FilePath = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER;
//                        if (!FilePath.Contains(".") || Mode == "EDIT") 
//                        {
//                            FilePath = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER + DataStagingInvoiceDoc[i].DOC_NEW_NM;
//                        }
//                        */

//                        dto.Param1 = "TX";
//                        var CountFile = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.CountFileInquiry", dto);
//                        int CountFileInt = Convert.ToInt32(CountFile[0].Result);
//                        if (CountFileInt > 1)
//                        {
//                            FilePath = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER + DataStagingInvoiceDoc[i].DOC_NEW_NM;
//                        }
//                        else
//                        {
//                            FilePath = DataStagingInvoiceDoc[i].DOC_TEMP_FOLDER;
//                        }
//                    }
                   
//                    FileName = DataStagingInvoiceDoc[i].DOC_NEW_NM.ToLower();
//                    SupplierCd = DataStagingInvoice[0].SUPP_CD;
//                    break;
//                }

//            }

//            if (String.IsNullOrWhiteSpace(FilePath))
//            {
//                CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVISSTD025E", new String[] { "Can't Find Directory Upload Folder Based On Staging" }, "Get File Tax Invoice", UserId);
//                IsError = 1;
//            }
            


//            if (IsError == 0)
//            {
//                string FilePathJpg = ConvertPdfToJpg(FilePath, FileName, SupplierCd,"TX");
//                string ResultDecode = DecodeTaxQr(FilePathJpg, dto, con, reportBatchName, UserId);
//                if (String.IsNullOrWhiteSpace(ResultDecode))
//                {
//                    CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303011E", new String[] { "Error Read Tax Qr" }, "Read QR Tax Invoice", UserId);
//                    IsError = 1;
//                }
//                else if (ResultDecode.Contains("Error") || ResultDecode.Contains("invalid"))
//                {
//                    string[] ResultDecodeArray = ResultDecode.Split(';');
//                    if (ResultDecode.Contains("invalid"))
//                    {
//                        log.Info("Tax private key invalid!");
//                        //Private Key Invalid;
//                        CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303011E", new String[] { ResultDecodeArray[0].ToString() }, "Read QR Tax Invoice", UserId);
//                    }
//                    IsError = 1;
//                }
//                else
//                {
//                    string[] ResultDecodeArray = ResultDecode.Split(';');
//                    string Link = ResultDecodeArray[0];
//                    VAT_IN_ScanBarcode VatInScanBarcode = new VAT_IN_ScanBarcode();

//                    //add by fid.ahmad 09-09-2024 Fixing issue internal server error 500 (DJP)
//                    int MaxTime = Convert.ToInt32(CSTDSystemMasterHelper.GetValue("DJP_SERVER", "MAX_TIME"));
//                    int DelayTime = Convert.ToInt32(CSTDSystemMasterHelper.GetValue("DJP_SERVER", "LOOP_TIME"));
                    
//                    for (int i = 0; i < MaxTime; i++)
//                    {
//                        try
//                        {
//                            CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVISSTD002I", new String[] { "Connect :" + (i + 1).ToString() }, "Connect To DJP Sever", UserId);
//                            VatInScanBarcode = ReceiveEFaktur(Link);
//                            if (VatInScanBarcode != null)
//                            {
//                                break;
//                            }
//                            else
//                            {
//                                Thread.Sleep(DelayTime * 1000);
//                            }
//                        }
//                        catch (Exception ex)
//                        {
//                            CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVISSTD025E", new String[] { ex.Message }, "Error Connect DJP Server", UserId);
//                            Thread.Sleep(DelayTime * 1000);
//                        }
                       
//                    }

//                    if (VatInScanBarcode != null)
//                    {
//                        string XmlTaxNo = VatInScanBarcode.kdJenisTransaksi + VatInScanBarcode.fgPengganti + VatInScanBarcode.noFaktur;

//                        if (XmlTaxNo.Length != 16)
//                        {
//                            CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303008E", new String[] { }, "Read QR Tax Invoice", UserId);
//                            IsError = 1;
//                        }

//                        if (IsError == 0)
//                        {
//                            var taxNo = DataStagingInvoice[0].TAX_NO;

//                            if (DataStagingInvoice[0].TAX_NO.Length > 16) 
//                            {
//                                taxNo = DataStagingInvoice[0].TAX_NO.Remove(4, 1);
//                            }

//                            if (XmlTaxNo != taxNo)
//                            {
//                                CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303010E", new String[] {"Tax Number", XmlTaxNo, DataStagingInvoice[0].TAX_NO }, "Read QR Tax Invoice", UserId);
//                                IsError = 1;
//                            }
//                        }
//                    }
//                }
//            }
//            return IsError;
//        }

//        public static VAT_IN_ScanBarcode ReceiveEFaktur(String InUrl)
//        {
//            string ErrorMessage = "";
//            string[] HeaderTemp = new string[15];
//            string[] DetailTemp = new string[9];

//            VAT_IN_ScanBarcode result = new VAT_IN_ScanBarcode();
//            detailTransaksi resultdetail = new detailTransaksi();
//            result.DetailTransaksi = new List<detailTransaksi>();
//            EFakturConfigDTO EFakturConfig = GetEFakturConfig();
//            //if (ErrorMessage != "")
//            //{
//            //    result.ErrorMessage = ErrorMessage;
//            //    return result;
//            //}
//            StringBuilder EFakturData = GetEFaktur(InUrl);
//            //if (ErrorMessage != "")
//            //{
//            //    result.ErrorMessage = ErrorMessage;
//            //    return result;
//            //}
//            //bool ProcessStatus = false;

//            try
//            {
//                ErrorMessage = EFakturValidate(EFakturConfig, EFakturData).ToString();
//                if ("".Equals(ErrorMessage))
//                {
//                    Dictionary<String, object> EFakturResult = GetEFakturResult(EFakturConfig, EFakturData);
//                    //Console.WriteLine("Hasil E-Faktur");

//                    //Console.WriteLine("Header Table > " + EFakturConfig.TargetHeaderTable);
//                    //Console.WriteLine("Header > " + EFakturConfig.HeaderName);
//                    Dictionary<String, object> EFakturHeader = (Dictionary<String, object>)EFakturResult[EFakturConfig.HeaderName];
//                    int index = 0;
//                    foreach (FieldMapDTO FieldMap in EFakturConfig.HeaderFields)
//                    {
//                        //Console.WriteLine("     > Name : " + FieldMap.fieldName);
//                        //Console.WriteLine("     > Map : " + FieldMap.fieldMap);
//                        //Console.WriteLine("     > Value : " + EFakturHeader[FieldMap.fieldName]);
//                        HeaderTemp[index] = EFakturHeader[FieldMap.fieldName].ToString();
//                        index++;
//                    }
//                    result.kdJenisTransaksi = HeaderTemp[0];
//                    result.fgPengganti = HeaderTemp[1];
//                    result.noFaktur = HeaderTemp[2];
//                    result.TanggalFaktur = DateTime.ParseExact(HeaderTemp[3], "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
//                    result.NPWPPenjual = HeaderTemp[4];
//                    result.NamaPenjual = HeaderTemp[5];
//                    result.AlamatPenjual = HeaderTemp[6];
//                    result.NPWPLawanTrans = HeaderTemp[7];
//                    result.NamaLawanTrans = HeaderTemp[8];
//                    result.AlamatLawanTrans = HeaderTemp[9];
//                    result.JmlDPP = HeaderTemp[10];
//                    result.JmlPPN = HeaderTemp[11];
//                    result.JmlPPnBM = HeaderTemp[12];
//                    result.StatusApproval = HeaderTemp[13];
//                    result.StatusFaktur = HeaderTemp[14];

//                    List<object> EFakturDetailsList = (List<object>)EFakturResult[EFakturConfig.DetailName];
//                    foreach (List<Dictionary<String, object>> EFakturDetails in EFakturDetailsList)
//                    {
//                        foreach (Dictionary<String, object> EFakturDetail in EFakturDetails)
//                        {
//                            //Console.WriteLine("Detail Table > " + EFakturConfig.TargetDetailTable);
//                            //Console.WriteLine("Detail > " + EFakturConfig.DetailName + " " + ++i);
//                            index = 0;
//                            foreach (FieldMapDTO FieldMap in EFakturConfig.DetailFields)
//                            {
//                                //Console.WriteLine("     > Name : " + FieldMap.fieldName);
//                                //Console.WriteLine("     > Map : " + FieldMap.fieldMap);
//                                //Console.WriteLine("     > Value : " + EFakturDetail[FieldMap.fieldName]);
//                                DetailTemp[index] = EFakturDetail[FieldMap.fieldName].ToString();
//                                index++;
//                            }
//                            result.DetailTransaksi.Add(new detailTransaksi()
//                            {
//                                Nama = DetailTemp[0],
//                                HargaSatuan = DetailTemp[1],
//                                JmlBarang = DetailTemp[2],
//                                HargaTotal = DetailTemp[3],
//                                Diskon = DetailTemp[4],
//                                DPP = DetailTemp[5],
//                                PPN = DetailTemp[6],
//                                TarifPPnBM = DetailTemp[7],
//                                PPnBM = DetailTemp[8]
//                            });
//                            Array.Clear(DetailTemp, 0, DetailTemp.Length);
//                        }
//                    }
//                    //Console.ReadLine();
//                    //ProcessStatus = true;
//                }
//                else { result.ErrorMessage = ErrorMessage; }
//            }
//            catch (Exception exception)
//            {
//                //Console.WriteLine(exception.Message);
//                ErrorMessage = exception.Message;
//            }
//            // nanti dibuka
//            //var tmmin = SystemRepository.Instance.GetTMMIN();
//            //string NPWPTMMIN = HelperRepository.Instance.GenNPWPFormat(result.NPWPLawanTrans);
//            //if (NPWPTMMIN == "invalid")
//            //{
//            //    return result;
//            //}
//            //if (NPWPTMMIN.Equals(tmmin[0].SYSTEM_VALUE_TEXT) == false)
//            //{
//            //    result.ErrorMessage = "TMMIN NPWP is incorrect.";
//            //}
//            // nanti dibuka
//            return result;
//        }

//        public static Dictionary<String, object> GetEFakturResult(EFakturConfigDTO EFakturConfig, StringBuilder EFakturData)
//        {
//            //VAT_IN_ScanBarcodeRepository message = new VAT_IN_ScanBarcodeRepository();
//            Dictionary<String, object> EFakturResultObject = new Dictionary<string, object>();

//            StringBuilder ValidMessage = new StringBuilder();
//            XmlDocument xmlDoc = new XmlDocument();
//            try
//            {
//                //FileStream fs = new FileStream("D:\\e-faktur.xml", FileMode.Open, FileAccess.Read);
//                xmlDoc.LoadXml(EFakturData.ToString());
//                //xmlDoc.Load(fs);
//                XmlNode HeaderNode = xmlDoc.GetElementsByTagName(EFakturConfig.HeaderName)[0];
//                Dictionary<String, object> EFakturHeader = new Dictionary<string, object>();
//                foreach (FieldMapDTO HeaderMapDTO in EFakturConfig.HeaderFields)
//                {
//                    EFakturHeader.Add(HeaderMapDTO.fieldName, ((XmlNode)(((XmlElement)HeaderNode).GetElementsByTagName(HeaderMapDTO.fieldName))[0]).InnerText);
//                }
//                EFakturResultObject.Add(EFakturConfig.HeaderName, EFakturHeader);

//                XmlNodeList DetailNodeList = ((XmlElement)HeaderNode).GetElementsByTagName(EFakturConfig.DetailName);

//                if (DetailNodeList.Count == 0)
//                {
//                    ValidMessage.Append("Node " + EFakturConfig.DetailName + " does't exists in " + EFakturConfig.HeaderName + ".\n");
//                }
//                else
//                {
//                    List<object> EFakturDetailsList = new List<object>();
//                    foreach (XmlNode DetailNode in DetailNodeList)
//                    {

//                        List<Dictionary<String, object>> EFakturDetails = new List<Dictionary<string, object>>();
//                        Dictionary<String, object> EFakturDetail = new Dictionary<string, object>();
//                        foreach (FieldMapDTO DetailMapDTO in EFakturConfig.DetailFields)
//                        {
//                            EFakturDetail.Add(DetailMapDTO.fieldName, ((XmlNode)(((XmlElement)DetailNode).GetElementsByTagName(DetailMapDTO.fieldName))[0]).InnerText);
//                        }
//                        EFakturDetails.Add(EFakturDetail);
//                        EFakturDetailsList.Add(EFakturDetails);
//                    }
//                    EFakturResultObject.Add(EFakturConfig.DetailName, EFakturDetailsList);
//                }
//            }
//            catch (XmlException xmlException)
//            {
//                Console.WriteLine(xmlException.Message);
//                //ErrorMessage = xmlException.Message;
//            }
//            catch (Exception exception)
//            {
//                //Console.WriteLine(exception.Message);
//                //ErrorMessage = exception.Message;
//            }
//            return EFakturResultObject;
//        }
//        public static StringBuilder EFakturValidate(EFakturConfigDTO EFakturConfig, StringBuilder EFakturData)
//        {
//            //VAT_IN_ScanBarcodeRepository message = new VAT_IN_ScanBarcodeRepository();
//            StringBuilder ValidMessage = new StringBuilder();
//            XmlDocument xmlDoc = new XmlDocument();
//            try
//            {
//                xmlDoc.LoadXml(EFakturData.ToString());
//                XmlNodeList HeaderNode = xmlDoc.GetElementsByTagName(EFakturConfig.HeaderName);
//                if (HeaderNode.Count == 0)
//                {
//                    ValidMessage.Append("Node " + EFakturConfig.HeaderName + " doesn't exists.\n");
//                }
//                else
//                {
//                    foreach (FieldMapDTO HeaderMapDTO in EFakturConfig.HeaderFields)
//                    {
//                        XmlNodeList HeaderField = ((XmlElement)HeaderNode[0]).GetElementsByTagName(HeaderMapDTO.fieldName);
//                        if (HeaderField.Count == 0)
//                        {
//                            ValidMessage.Append("Node " + HeaderMapDTO.fieldName + " doesn't exists in " + EFakturConfig.HeaderName + ".\n");
//                        }
//                    }
//                    XmlNodeList DetailNode = ((XmlElement)HeaderNode[0]).GetElementsByTagName(EFakturConfig.DetailName);
//                    if (DetailNode.Count == 0)
//                    {
//                        ValidMessage.Append("Node " + EFakturConfig.DetailName + " doesn't exists in " + EFakturConfig.HeaderName + ".\n");
//                    }

//                    foreach (FieldMapDTO DetailMapDTO in EFakturConfig.DetailFields)
//                    {
//                        XmlNodeList DetailField = ((XmlElement)DetailNode[0]).GetElementsByTagName(DetailMapDTO.fieldName);
//                        if (DetailField.Count == 0)
//                        {
//                            ValidMessage.Append("Node " + DetailMapDTO.fieldName + " doesn't exists in " + EFakturConfig.DetailName + ".\n");
//                        }
//                    }
//                }
//            }
//            catch (XmlException xmlException)
//            {
//                Console.WriteLine(xmlException.Message);
//                //ErrorMessage = xmlException.Message;
//            }
//            catch (Exception exception)
//            {
//                Console.WriteLine(exception.Message);
//               // ErrorMessage = exception.Message;
//            }
//            return ValidMessage;
//        }

//        public static StringBuilder GetEFaktur(String InUrl)
//        {
//            // used to build entire input
//            StringBuilder EFakturData = new StringBuilder();

//            try
//            {
//                String Url = InUrl;
//                // dibuka untuk default
//                //bool NeedProxy = true;
//                string MyProxyHostString = "proxy.toyota.co.id";
//                string MyProxyUser = "istd.temp";
//                string MyProxyPassword = "toyota123";
//                string MyProxyDomain = "toyota";
//                int MyProxyPort = 3128;

//                // dibuka untuk repository
//                //List<consumable.Models.SystemProperty.SystemProperty> proxyResult = SystemPropertyRepository.Instance.GetProxy();
//                bool NeedProxy = false;
//                //if (proxyResult[0].SYSTEM_VALUE_TEXT.ToUpper() == "True".ToUpper())
//                //{
//                //    NeedProxy = true;
//                //}
//                //string MyProxyHostString = proxyResult[1].SYSTEM_VALUE_TEXT;
//                //string MyProxyUser = proxyResult[2].SYSTEM_VALUE_TEXT;
//                //string MyProxyPassword = proxyResult[3].SYSTEM_VALUE_TEXT;
//                //string MyProxyDomain = proxyResult[4].SYSTEM_VALUE_TEXT;
//                //int MyProxyPort = Convert.ToInt32(proxyResult[5].SYSTEM_VALUE_TEXT);

//                // used on each read operation
//                byte[] buf = new byte[8192];

//                // prepare the web page we will be asking for
//                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url);

//                // execute the request
//                if (NeedProxy)
//                {
//                    IWebProxy proxy = new WebProxy(MyProxyHostString, MyProxyPort);
//                    proxy.Credentials = new NetworkCredential(MyProxyUser, MyProxyPassword, MyProxyDomain);
//                    request.Proxy = proxy;
//                }
//                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

//                // we will read data via the response stream
//                Stream resStream = response.GetResponseStream();

//                string tempString = null;
//                int count = 0;

//                do
//                {
//                    // fill the buffer with data
//                    count = resStream.Read(buf, 0, buf.Length);

//                    // make sure we read some data
//                    if (count != 0)
//                    {
//                        // translate from bytes to ASCII text
//                        tempString = Encoding.ASCII.GetString(buf, 0, count);
//                        if (tempString.IndexOf("Faktur tidak Valid") != -1)
//                        {
//                            //ErrorMessage = "Invalid QR Code.";
//                            Console.WriteLine("Invalid QR Code.");
//                        }

//                        // continue building the string
//                        EFakturData.Append(tempString);
//                    }
//                }
//                while (count > 0); // any more data to read?

//                //print out page source
//                //Console.WriteLine(EFakturData.ToString());
//                //Console.ReadLine();
//            }
//            catch (WebException webException)
//            {
//                Console.WriteLine(webException.Message);
//                //ErrorMessage = webException.Message;
//                throw webException;
//            }
//            catch (Exception exception)
//            {
//                Console.WriteLine(exception.Message);
//                //ErrorMessage = exception.Message;

//                throw exception;
//            }

//            return EFakturData;
//        }

//        public static EFakturConfigDTO GetEFakturConfig()
//        {
//            EFakturConfigDTO EFakturConfigDTO = new EFakturConfigDTO();

//            XmlDocument xmlDoc = new XmlDocument();
//            try
//            {
//                //var path = Path.Combine(Server.MapPath("~/Resources/SqlMapping/InvoiceVerification/"), "MapField.xml");
//                //string path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), @"Common\Xml\MapField.xml");
//                //string path = "D:/Project Fujitsu/VISION/SourceCode/SOURCE_CODE_GIT_LOCAL/BatchOdb/VISIONBatch/Resources/SqlMapping/InvoiceVerification/MapField.xml";
//                string path = CSTDSystemMasterHelper.GetValue("0303", "XML_PATH_DIRECTORY");
//                // xmlDoc.Load(HostingEnvironment.MapPath("~/Resources/SqlMapping/InvoiceVerification/MapField.xml"));
//                xmlDoc.Load(path);
//                //var path = Path.Combine(Server.MapPath("~/Content/UploadFile"), "a");
//                //xmlDoc.Load(HostingEnvironment.MapPath("~/Resources/SqlMapping/InvoiceVerification/MapField.xml"));

//                EFakturConfigDTO.TargetHeaderTable = ((XmlNode)xmlDoc.GetElementsByTagName("tableHeaderMap")[0]).InnerText;
//                EFakturConfigDTO.TargetDetailTable = ((XmlNode)xmlDoc.GetElementsByTagName("tableDetailMap")[0]).InnerText;
//                EFakturConfigDTO.HeaderName = ((XmlNode)xmlDoc.GetElementsByTagName("headerName")[0]).InnerText;
//                EFakturConfigDTO.DetailName = ((XmlNode)xmlDoc.GetElementsByTagName("detailName")[0]).InnerText;
//                List<FieldMapDTO> HeaderFields = new List<FieldMapDTO>();
//                foreach (XmlNode HeaderFieldNodes in xmlDoc.GetElementsByTagName("headerField"))
//                {
//                    FieldMapDTO FieldMap = new FieldMapDTO();
//                    FieldMap.fieldName = ((XmlNode)(((XmlElement)HeaderFieldNodes).GetElementsByTagName("name")[0])).InnerText;
//                    FieldMap.fieldMap = ((XmlNode)(((XmlElement)HeaderFieldNodes).GetElementsByTagName("map")[0])).InnerText;
//                    HeaderFields.Add(FieldMap);
//                }
//                EFakturConfigDTO.HeaderFields = HeaderFields;
//                List<FieldMapDTO> DetailFields = new List<FieldMapDTO>();
//                foreach (XmlNode DetailFieldNodes in xmlDoc.GetElementsByTagName("detailField"))
//                {
//                    FieldMapDTO FieldMap = new FieldMapDTO();
//                    FieldMap.fieldName = ((XmlNode)(((XmlElement)DetailFieldNodes).GetElementsByTagName("name")[0])).InnerText;
//                    FieldMap.fieldMap = ((XmlNode)(((XmlElement)DetailFieldNodes).GetElementsByTagName("map")[0])).InnerText;
//                    DetailFields.Add(FieldMap);
//                }
//                EFakturConfigDTO.DetailFields = DetailFields;
//            }
//            catch (XmlException xmlException)
//            {
//                Console.WriteLine(xmlException.Message);
//                //ErrorMessage = xmlException.Message;
//            }
//            catch (Exception exception)
//            {
//                Console.WriteLine(exception.Message);
//                //ErrorMessage = exception.Message;
//            }
//            return EFakturConfigDTO;
//        }
//        private string ConvertPdfToJpg(string path, string fileName,string SupplierCd,string Type)
//        {
//            string result = "";
//            //Load a PDF
//            Spire.Pdf.PdfDocument doc = new Spire.Pdf.PdfDocument();
//            doc.LoadFromFile(path);
//            string folderPath = CSTDSystemMasterHelper.GetValue("0303", "DOC_TEMP_JPG");
//            int Dpi = 200;
//            //Save to PNG images
//            if (Type == "IN")
//            {
//                //using spire.pdf
              
//                for (int i = 0; i < doc.Pages.Count; i++)
//                {
//                    if (i == 0)
//                    {
//                        using (Image image = doc.SaveAsImage(i, Dpi, Dpi))
//                        {
//                            //string imagePathOutput = folderPath + SupplierCd+"\\" + fileName.Replace(".pdf", ".jpg");
//                            string imagePathOutput = folderPath + fileName.Replace(".pdf", ".jpg");
//                            image.Save(imagePathOutput, System.Drawing.Imaging.ImageFormat.Jpeg);
//                            result = imagePathOutput;

//                        }
//                    }

//                }
               
                

//                //using Ghostscript
//                /*
//                using (var rasterizer = new GhostscriptRasterizer())
//                {
//                    rasterizer.Open(path);

//                    int pageNumber = 1; // get first page
//                    int pageNumberCount = rasterizer.PageCount;
//                    var image = rasterizer.GetPage(Dpi, pageNumber);
//                    string imagePathOutput = folderPath + fileName.Replace(".pdf", ".jpg");
//                    image.Save(imagePathOutput, System.Drawing.Imaging.ImageFormat.Jpeg);
//                    result = imagePathOutput;
//                    rasterizer.Close();
//                }
//                */
               
             
//            }
//            else
//            {
//                // using spire.pdf have limitation maximum 10 pages
//                /*
//                int lastpage = doc.Pages.Count;
//                for (int i = 0; i < doc.Pages.Count; i++)
//                {
//                    if (i + 1 == lastpage)
//                    {
//                        using (Image image = doc.SaveAsImage(i, Dpi, Dpi))
//                        {
//                            //string imagePathOutput = folderPath + SupplierCd+"\\" + fileName.Replace(".pdf", ".jpg");
//                            string imagePathOutput = folderPath + fileName.Replace(".pdf", ".jpg");
//                            image.Save(imagePathOutput, System.Drawing.Imaging.ImageFormat.Jpeg);
//                            result = imagePathOutput;

//                        }
//                    }

//                }
//                */


//                //using GhostScript 
                
//                using (var rasterizer = new GhostscriptRasterizer())
//                {
//                    rasterizer.Open(path);
//                    int pageNumberCount = rasterizer.PageCount; // get last page
//                    var image = rasterizer.GetPage(Dpi, pageNumberCount);
//                    string imagePathOutput = folderPath + fileName.Replace(".pdf", ".jpg");
//                    image.Save(imagePathOutput, System.Drawing.Imaging.ImageFormat.Jpeg);
//                    result = imagePathOutput;
//                    rasterizer.Close();
//                }
                


//            }



//            doc.Close();


//            return result;
//        }


//        private string ConvertPdfToPng(string path, string fileName)
//        {
//            string result = "";
//            string folderPath = CSTDSystemMasterHelper.GetValue("0303", "DOC_TEMP_JPG");
//            int Dpi = 500;
//            //Save to PNG images
//            using (var rasterizer = new GhostscriptRasterizer())
//            {
//                rasterizer.Open(path);

//                int pageNumber = 1; // get first page
//                int pageNumberCount = rasterizer.PageCount;
//                var image = rasterizer.GetPage(Dpi, pageNumber);
//                string imagePathOutput = folderPath + fileName.Replace(".pdf", ".png");
//                image.Save(imagePathOutput, System.Drawing.Imaging.ImageFormat.Png);
//                result = imagePathOutput;
//                rasterizer.Close();
//            }
//            return result;
//        }

//        private string DecodeEncryptQr(string folderPath, string PrivateKey, InvoiceVerificationDTO dto,SqlConnection con, string reportBatchName, string UserId)
//        {
//            int QrPageFound=0;
//            string result = "";
//            var path = folderPath;
//            var reader = new BarcodeReaderGeneric();
//            for (int i = 0; i < 100; i++)
//            {
//                if (result == "")
//                {
//                    Bitmap image = (Bitmap)System.Drawing.Image.FromFile(path);

//                    using (var bitmap = (Bitmap)Image.FromFile(path))
//                    {
//                        result = DecodeQr(bitmap, false, new List<BarcodeFormat> { BarcodeFormat.QR_CODE }, PrivateKey, dto, con, reportBatchName, UserId);
//                        if (result.Contains(";"))
//                        {
//                            QrPageFound = i + 1;
//                        }
//                    }
//                }

//            }


//            if (QrPageFound > 0 && !result.Contains("Error"))
//            {
//                Console.WriteLine("Qr Found on Page :" + QrPageFound.ToString());
//            }
//            else if (QrPageFound == 0 && !result.Contains("Error"))
//            {
//                result = "Error : Qr Not Found";
//                Console.WriteLine("Qr Not Found");
//            }
            
//            return result;
//        }

//        private string DecodeTaxQr(string folderPath, InvoiceVerificationDTO dto, SqlConnection con, string reportBatchName, string UserId)
//        {
//            string result = "";
//            var path = folderPath;
//            var reader = new BarcodeReaderGeneric();

//            for (int i = 0; i < 4; i++)
//            {
//                if (result == "")
//                {
//                    Bitmap image = (Bitmap)System.Drawing.Image.FromFile(path);

//                    using (var bitmap = (Bitmap)Image.FromFile(path))
//                    {
//                        result = DecodeTaxQrProcess(bitmap, false, new List<BarcodeFormat> { BarcodeFormat.QR_CODE }, dto, con, reportBatchName, UserId);
//                    }
//                }
//            }
//            return result;
//        }

//        private string DecodeTaxReimburse(string folderPath, InvoiceVerificationDTO dto, SqlConnection con, string reportBatchName, string UserId)
//        {
//            string result = "";
//            var path = folderPath;
//            var reader = new BarcodeReaderGeneric();

//            for (int i = 0; i < 4; i++)
//            {
//                if (result == "")
//                {
//                    Bitmap image = (Bitmap)System.Drawing.Image.FromFile(path);

//                    using (var bitmap = (Bitmap)Image.FromFile(path))
//                    {
//                        result = DecodeTaxQrProcess(bitmap, false, new List<BarcodeFormat> { BarcodeFormat.QR_CODE }, dto, con, reportBatchName, UserId);
//                    }
//                    image.Dispose();
//                }
//            }
//            return result;
//        }

//        private static string DecodeQr(Bitmap bitmap, bool tryMultipleBarcodes, IList<BarcodeFormat> possibleFormats, string Key, InvoiceVerificationDTO dto, SqlConnection con, string reportBatchName, string UserId)
//        {
//            string result = "";
//            BarcodeReader barcodeReader = new BarcodeReader();
//            var previousFormats = barcodeReader.Options.PossibleFormats;

//            if (possibleFormats != null)
//                barcodeReader.Options.PossibleFormats = possibleFormats;

//            barcodeReader.Options.TryHarder = true;
//            barcodeReader.TryInverted = true;
//            barcodeReader.AutoRotate = true;


//            Result[] resultqr = barcodeReader.DecodeMultiple(bitmap);
//            if (resultqr != null)
//            {
//                if (resultqr.Count() == 1)
//                {
//                    result = resultqr[0].Text;
//                    string decryptTrue = DecryptString(Key, result);
//                    result = result + ";" + decryptTrue;
//                }
//                else
//                {
//                    CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303002E", new String[] { }, "Read QR Invoice", UserId);
//                    result = "Error : Multiple Qr Code Found";
//                }

//            }
//            else
//            {
//                //CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303001E", new String[] { }, "Read QR Invoice", UserId);
//                result = "Error : Qr Code Not Found";
//            }
//            return result;
//        }


//        private static string ReadQrImagePng(string PathPng, SqlConnection con, string ProcessId,string UserId)
//        {
//            string result = "";
//            CSTDDBLogUtil.CreateLogDetail(con, ProcessId, "MVISSTD002I", new String[] { "Scan Qr Code" }, "Scanning Qr Code", UserId);
//            using (Parser parser = new Parser(PathPng))
//            {
//                IEnumerable<PageBarcodeArea> barcodes = parser.GetBarcodes();

//                if (barcodes.Count() == 1)
//                {
//                    foreach (PageBarcodeArea barcode in barcodes)
//                    {
//                        result = barcode.Value;
//                    }
//                }
//                else if (barcodes.Count() == 0)
//                {
//                    CSTDDBLogUtil.CreateLogDetail(con, ProcessId, "MVIS0303001E", new String[] { }, "Read QR Invoice", UserId);
//                    result = "Error : Qr Code Not Found";
//                }
//                else
//                {
//                    int CountQr = 0;
//                    foreach (PageBarcodeArea barcode in barcodes)
//                    {
//                        if (barcode.CodeTypeName == "QR")
//                        {
//                            CountQr++;
//                            result = barcode.Value;
//                        }
//                    }

//                    if (CountQr > 1)
//                    {
//                        CSTDDBLogUtil.CreateLogDetail(con, ProcessId, "MVIS0303002E", new String[] { }, "Read QR Invoice", UserId);
//                        result = "Error : Multiple Qr Code Found";
//                    }

                    
//                }
                
//            }
//            return result;

//        }


//        private static string DecodeTaxQrProcess(Bitmap bitmap, bool tryMultipleBarcodes, IList<BarcodeFormat> possibleFormats, InvoiceVerificationDTO dto, SqlConnection con, string reportBatchName, string UserId)
//        {
//            string result = "";
//            BarcodeReader barcodeReader = new BarcodeReader();
//            var previousFormats = barcodeReader.Options.PossibleFormats;

//            if (possibleFormats != null)
//                barcodeReader.Options.PossibleFormats = possibleFormats;

//            barcodeReader.Options.TryHarder = true;
//            barcodeReader.TryInverted = true;
//            barcodeReader.AutoRotate = true;


//            Result[] resultqr = barcodeReader.DecodeMultiple(bitmap);
//            if (resultqr != null)
//            {
//                if (resultqr.Count() == 1)
//                {
//                    result = resultqr[0].Text;
//                }
//                else
//                {
//                    CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303007E", new String[] { }, "Read Tax QR Invoice", UserId);
//                    result = "Error : Multiple Tax Qr Code Found";
//                }

//            }
//            else
//            {
//                CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303006E", new String[] { }, "Read Tax QR Invoice", UserId);
//                result = "Error : Tax Qr Code Not Found";
//            }
//            return result;
//        }
//        public static string DecryptString(string key, string cipherText)
//        {
//            string result = null;
//            byte[] iv = new byte[16];
//            try
//            {
//                byte[] buffer = Convert.FromBase64String(cipherText);
//                using (Aes aes = Aes.Create())
//                {
//                    aes.Key = Encoding.UTF8.GetBytes(key);
//                    aes.IV = iv;
//                    ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

//                    using (MemoryStream memoryStream = new MemoryStream(buffer))
//                    {
//                        using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, decryptor, CryptoStreamMode.Read))
//                        {
//                            using (StreamReader streamReader = new StreamReader((Stream)cryptoStream))
//                            {
//                                result = streamReader.ReadToEnd();
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                result = "Error: " + ex.Message;
//                if (result.Contains("Padding is invalid and cannot be removed"))
//                {
//                    result = "ERROR: Private Key is invalid";
//                }
//                return result;
//            }

//            return result;
//        }

//        public int CompareQrWithInputStepA(IList<InvoiceVerificationDTO> DataStagingInvoice,string [] QrValue, InvoiceVerificationDTO dto, SqlConnection con, string reportBatchName, string UserId)
//        {
//            //Step 5 Compare Qr Invoice vs Key In Parameter
//            Console.WriteLine("Step 5. COmpare QR Invoice Key In Parameter");
//            CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVISSTD002I", new String[] { "Compare QR Invoice" }, "Compare QR Invoice", UserId);
//            int ErrorFlag = 0;
//            string SystemIdentification = QrValue[0];
//            string SupplierInvoiceNo = QrValue[1];
//            string InvoiceTaxNo = QrValue[5];
//            if (InvoiceTaxNo == "-")
//            {
//                InvoiceTaxNo = "";
//            }

//            if (InvoiceTaxNo != "")
//            {
//                if (DataStagingInvoice[0].TAX_NO == null)
//                {
//                    DataStagingInvoice[0].TAX_NO = "";
//                }
//            }
//            else
//            {
//                DataStagingInvoice[0].TAX_NO = "";
//            }

//            string SystemIdentificationMaster = CSTDSystemMasterHelper.GetValue("0303", "SYSTEM_ID");
//            if (SystemIdentificationMaster != SystemIdentification)
//            {
//                CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303004E", new String[] { "System Identification", SystemIdentificationMaster, SystemIdentification }, "Compare QR Invoice", UserId);
//                ErrorFlag = 1;

//            }
//            if (DataStagingInvoice[0].INV_NO != SupplierInvoiceNo)
//            {
//                CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303014E", new String[] { "Supplier Invoice No", SupplierInvoiceNo, DataStagingInvoice[0].INV_NO, SupplierInvoiceNo.Length.ToString(), DataStagingInvoice[0].INV_NO.Length.ToString() }, "Compare QR Invoice", UserId);
//                ErrorFlag = 1;
//            }
//            if (DataStagingInvoice[0].TAX_NO != InvoiceTaxNo)
//            {
//                CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303014E", new String[] { "Tax Invoice No", InvoiceTaxNo , DataStagingInvoice[0].TAX_NO, InvoiceTaxNo.Length.ToString(), DataStagingInvoice[0].TAX_NO.Length.ToString() }, "Compare QR Invoice", UserId);
//                ErrorFlag = 1;
//            }

//            return ErrorFlag;
//        }

//        public int CompareQrWithInputStepB(IList<InvoiceVerificationDTO> DataStagingInvoice, string[] QrValue, InvoiceVerificationDTO dto, SqlConnection con, string reportBatchName, string UserId)
//        {
//            int ErrorFlag = 0;
//            string InvoiceTaxNo = QrValue[5];
//            if (DataStagingInvoice[0].TAX_AMT == "0" || DataStagingInvoice[0].TAX_AMT == "-")
//            {
//                DataStagingInvoice[0].TAX_AMT = "0.00";
//            }
            

//            string AmountBeforeTax = QrValue[2];
//            string TotalInvoiceAmount = QrValue[3];
//            string InvoiceTaxAmount = QrValue[4];

//            if (InvoiceTaxAmount == "-" || InvoiceTaxAmount == "0")
//            {
//                InvoiceTaxAmount = "0.00";
//            }



//            string Currency = DataStagingInvoice[0].CURR_CD;
//            ErrorFlag = CheckSpace(AmountBeforeTax);
//            if (ErrorFlag==1)
//            {
//                CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303012E", new String[] { "Amount Before Tax" }, "Compare QR Invoice", UserId);
//            }
//            else
//            {
//                ErrorFlag = CheckSpace(InvoiceTaxAmount);
//                if (ErrorFlag == 1)
//                {
//                    CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303012E", new String[] { "Invoice Tax Amount" }, "Compare QR Invoice", UserId);
//                }
//                else
//                {
//                    ErrorFlag = CheckSpace(TotalInvoiceAmount);
//                    if (ErrorFlag == 1)
//                    {
//                        CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303012E", new String[] { "Total Invoice Amount" }, "Compare QR Invoice", UserId);
//                    }
//                }
//            }

//            //Step 6 Compare Amount from QR and Key In Screen
//            Console.WriteLine("Step 6. Compare Amount from QR and Key In Screen");
//            if (ErrorFlag == 0)
//            {

//                AmountBeforeTax = RoundAmount(AmountBeforeTax, Currency);
//                InvoiceTaxAmount = RoundAmount(InvoiceTaxAmount, Currency);
//                TotalInvoiceAmount = RoundAmount(TotalInvoiceAmount, Currency);

//                CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVISSTD002I", new String[] { "Compare QR Amount" }, "Compare QR Amount", UserId);
//                if (DataStagingInvoice[0].TOTAL_GR_SA != AmountBeforeTax)
//                {
//                    CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303004E", new String[] { "Amount Before Tax", AmountBeforeTax, DataStagingInvoice[0].TOTAL_GR_SA }, "Compare QR Invoice", UserId);
//                    ErrorFlag = 1;
//                }


//                //add by fid.ahmad 11-12-2023
//                //add tolerance for tax amount
//                string TaxAmountToleranceFlag = CSTDSystemMasterHelper.GetValue("0303", "TOLERANCE_TAX_AMT");
//                decimal TaxAmountTolerance = Convert.ToDecimal(CSTDSystemMasterHelper.GetValueNum("0303", "TOLERANCE_TAX_AMT"));
//                if (TaxAmountToleranceFlag == "1")
//                {
//                    decimal CalculateTaxAmount = Math.Abs(Convert.ToDecimal(DataStagingInvoice[0].TAX_AMT) - Convert.ToDecimal(InvoiceTaxAmount));
//                    if (CalculateTaxAmount > TaxAmountTolerance)
//                    {
//                        CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303004E", new String[] { "Invoice Tax Amount", InvoiceTaxAmount, DataStagingInvoice[0].TAX_AMT }, "Compare QR Invoice", UserId);
//                        ErrorFlag = 1;
//                    }
                   
//                }
//                else
//                {
//                    if (DataStagingInvoice[0].TAX_AMT != InvoiceTaxAmount)
//                    {
//                        CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303004E", new String[] { "Invoice Tax Amount", InvoiceTaxAmount, DataStagingInvoice[0].TAX_AMT }, "Compare QR Invoice", UserId);
//                        ErrorFlag = 1;
//                    }
//                }
                



//                dto.Param1 = DataStagingInvoice[0].TTL_INV_AMT;
               
//                //dto.Param3 = DataStagingInvoice[0].TAX_CD;
//                if (DataStagingInvoice[0].SCREEN_MODE == "EDIT")
//                {
//                    dto.Param2 = "0.00";
//                }
//                else
//                {
//                    dto.Param2 = DataStagingInvoice[0].WHT_AMT;
//                }
//                dto.Param3 = DataStagingInvoice[0].WHT_CD;
//                var GetTotalAmount = CSTDMapper.Instance().QueryForList<InvoiceVerificationDTO>("InvoiceVerification.GetTotalAmount", dto);

//                decimal TotalAmountDecimal = Convert.ToDecimal(GetTotalAmount[0].Result);
//                decimal GetTotalInvoiceAmount = Convert.ToDecimal(TotalInvoiceAmount);

//                string StampToleranceFlag = (CSTDSystemMasterHelper.GetValue("0303", "TOLERANCE_STAMP"));
//                if (StampToleranceFlag == "1")
//                {
//                    decimal StampTolerance = Convert.ToDecimal(CSTDSystemMasterHelper.GetValueNum("0303", "TOLERANCE_STAMP"));

//                    if (GetTotalInvoiceAmount - TotalAmountDecimal == 0 || (GetTotalInvoiceAmount > TotalAmountDecimal && (GetTotalInvoiceAmount - TotalAmountDecimal == StampTolerance)))
//                    {
//                        //true
//                    }
//                    else
//                    {
//                        //add by fid.ahmad 11-12-2023
//                        //add tolerance for total invoice amount
//                        if (TaxAmountToleranceFlag == "1")
//                        {
//                            decimal CalculateTotalInvoiceAmount = Math.Abs(Convert.ToDecimal(GetTotalInvoiceAmount) - Convert.ToDecimal(TotalAmountDecimal));
//                            if (CalculateTotalInvoiceAmount > TaxAmountTolerance)
//                            {
//                                CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303004E", new String[] { "Total Invoice Amount", TotalInvoiceAmount, TotalAmountDecimal.ToString() }, "Compare QR Invoice", UserId);
//                                ErrorFlag = 1;
//                            }
//                        }
//                        else
//                        {
//                            if (DataStagingInvoice[0].EXPIRED_VAT_FLAG != "Y")
//                            {
//                                CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303004E", new String[] { "Total Invoice Amount", TotalInvoiceAmount, TotalAmountDecimal.ToString() }, "Compare QR Invoice", UserId);
//                                ErrorFlag = 1;
//                            }
//                        }
                       
                       
//                    }
//                }
//                else
//                {

//                    //add by fid.ahmad 11-12-2023
//                    //add tolerance for total invoice amount
//                    if (TaxAmountToleranceFlag == "1")
//                    {
//                        decimal CalculateTotalInvoiceAmount = Math.Abs(Convert.ToDecimal(GetTotalInvoiceAmount) - Convert.ToDecimal(TotalAmountDecimal));
//                        if (CalculateTotalInvoiceAmount > TaxAmountTolerance)
//                        {
//                            CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303004E", new String[] { "Total Invoice Amount", TotalInvoiceAmount, TotalAmountDecimal.ToString() }, "Compare QR Invoice", UserId);
//                            ErrorFlag = 1;
//                        }
//                    }
//                    else
//                    {
//                        if (TotalAmountDecimal != GetTotalInvoiceAmount)
//                        {
//                            if (DataStagingInvoice[0].EXPIRED_VAT_FLAG != "Y")
//                            {
//                                CSTDDBLogUtil.CreateLogDetail(con, dto.ProcessId.ToString(), "MVIS0303004E", new String[] { "Total Invoice Amount", TotalInvoiceAmount, TotalAmountDecimal.ToString() }, "Compare QR Invoice", UserId);
//                                ErrorFlag = 1;
//                            }

//                        }
//                    }

                    
//                }
               

//            }
//            return ErrorFlag;
//        }

//        public void toPNG(string pdfFile, string pngFile)
//        {
//            int desired_x_dpi = 400;
//            //int desired_y_dpi = 400;

//            string inputPdfPath = pdfFile;
//            string outputPath = Path.GetFullPath(pngFile);


//            GhostscriptVersionInfo _lastInstalledVersion = null;
//            GhostscriptRasterizer _rasterizer = null;

//            _lastInstalledVersion =
//                GhostscriptVersionInfo.GetLastInstalledVersion(
//                        GhostscriptLicense.GPL | GhostscriptLicense.AFPL,
//                        GhostscriptLicense.GPL);

//            _rasterizer = new GhostscriptRasterizer();

//            _rasterizer.Open(inputPdfPath, _lastInstalledVersion, false);

//            Image img = _rasterizer.GetPage(desired_x_dpi, _rasterizer.PageCount);

//            img.Save(pngFile, ImageFormat.Png);
//            _rasterizer.Close();


//        }

//        public string RoundAmount(string Amount, string Currency)
//        {
//            string result = Amount;
//            if (Currency == "IDR")
//            {
//                decimal InvoiceTaxAmountDecimal = Math.Round(Convert.ToDecimal(Amount.Replace(",", "")), 0);
//                result = InvoiceTaxAmountDecimal.ToString() + ".00";
//            }
//            return result;
//        }

//        public int CheckSpace(string Amount)
//        {
//            int Flag = 0;
//            if (Amount.Contains(" "))
//            {
//                Flag = 1;
//            }
//            return Flag;
//        }



//    }
//}
