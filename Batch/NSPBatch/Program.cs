using Common.STD.Base;
using Common.STD.Util;
using log4net;
using log4net.Appender;
using log4net.Config;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace NSPBatch
{
    public class Program
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(Program));

        public static void Main(string[] args)
        {
            try
            {
                if (args.Length == 0)
                {
                    string param = "NCS$NCS_FILE$data$8r99$";
                    Console.WriteLine(param.Split('$').Length);
                }
                //if (args.Length == 0) args = new String[] { "SafetyStockUpload", "rsc.admin", "2", @"C:\APP_DATA\NSP\Upload\SafetyStock_UploadTemplate (1)_20230307065630.xlsx" };
                

                string batchId = args[0] ?? "";
                string userId = args[1] ?? "";
                //string userLocation = args[2] ?? "";
                string processId = args[2] ?? "";
                string userLocation = "";

                if (!string.IsNullOrEmpty(batchId) && !string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(processId))
                {
                    Assembly assembly = typeof(Program).Assembly; // in the same assembly!
                    CSTDProperties.PropertiesPath = CSTDStringUtil.GetApplicationResourcesPath;
                    CSTDMapper.SqlMapConfigLocation = "Resources/IBatisNetConfig/SqlMapReport.config";

                    //Change File Log Location
                    XmlConfigurator.Configure();
                    log4net.Repository.Hierarchy.Hierarchy h = (log4net.Repository.Hierarchy.Hierarchy)LogManager.GetRepository();
                    //CSTDDBLogUtil.CreateStartLog(CSTDDBUtil.GetNonPooledConnection, processId, null, batchId, userId, "Start Batch Process");
                    //Remark By Fid)Ahmad
                    //28-09-2020
                    //CSTDDBLogUtil.CreateLogDetail(CSTDDBUtil.GetNonPooledConnection, processId, "MCSTSTD144I", new String[] { "Batch Execution" }, " Start Batch Excecution", userId);
                    // Create Log File By Function Id and Process Id
                    foreach (IAppender a in h.Root.Appenders)
                    {
                        if (a is FileAppender)
                        {
                            FileAppender fa = (FileAppender)a;
                            string sNowDate = CSTDDateUtil.GetCurrentDBDate().ToLongDateString();
                            // Programmatically set this to the desired location here
                            string FileLocationinWebConfig = fa.File;
                            string logFileLocation = FileLocationinWebConfig.Substring(0, FileLocationinWebConfig.LastIndexOf('\\')) + "\\Logs\\NSPBatch_" + batchId + "_" + processId + "_" + CSTDDateUtil.GetCurrentDBDate().ToString("yyyyMMddHHmmssfff") + ".log";// +_Project + "\\" + _CustomerName + "\\" + sNowDate + ".log";

                            fa.File = logFileLocation;
                            fa.ActivateOptions();
                            break;
                        }
                    }

                    log.Info("======================================================================================");
                    log.Info("Start Executing Batch: " + batchId + ", Process ID: " + processId + ", Requested By: " + userId);

                    // string reportType = "Report." + "IPOMS" + "." + batchId + "." + batchId + "Main";// full name - i.e. with namespace (perhaps concatenate)
                    string batchType = batchId + "Main";
                    log.Info(batchType);
                    Type type = getTypeByName(batchType)[0];

                    CSTDBaseReport report = (CSTDBaseReport)Activator.CreateInstance(type);

                    Dictionary<string, object> result = report.ExecuteReport(processId, batchId, userId, args, userLocation);

                    log.Info("Finished Execute Report " + batchId);
                }
                else
                {
                    log.Info("ERROR --> Execute Report " + (batchId ?? "") + " FAILED due to report argument is not setup properly!");
                    log.Info("Function ID: " + batchId + ", Process ID: " + processId + ", Requested By: " + userId);
                }
            }
            catch (Exception e1)
            {
                log.Info("Execute Report Error " + e1.Message + "\n" + e1.StackTrace + "\n" + e1.InnerException);
            }
        }
        public static Type[] getTypeByName(string className)
        {
            List<Type> returnVal = new List<Type>();
            Assembly a = typeof(Program).Assembly;
            Type[] assemblyTypes = a.GetTypes();
            for (int j = 0; j < assemblyTypes.Length; j++)
            {
                if (assemblyTypes[j].Name == className)
                {
                    returnVal.Add(assemblyTypes[j]);
                }
            }
            return returnVal.ToArray();
        }
    }
}
