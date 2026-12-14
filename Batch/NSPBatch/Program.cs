using Common.STD.Base;
using Common.STD.Util;
using log4net;
using log4net.Appender;
using log4net.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;

namespace NSPBatch
{
    public static class Program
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

				//if (args.Length == 0) args = new String[] { "SubManifestUpload", "nsp.admin", "7299", @"D:\download\Submanifest_Template.xlsx", "5309" };
				//if (args.Length == 0) args = new String[] { "TM01", "nsp.admin", "7299", @"D:\download\TM01.xlsx", "5309" }; 

				//if (args.Length == 0) args = new String[] { "YellowLineCYStockCalculation", "nsp.admin", "350", "MY 2026", "5309" };
				//if (args.Length == 0) args = new String[] { "NQCChildPartUpload", "nsp.admin", "999", "C:\\APP_DATA\\NSP\\Excel Upload Child Part.xlsx", "1000" };
				//if (args.Length == 0) args = new String[] { "NQCSynchronization", "nsp.admin", "109571", "202612", "1000" };

				string batchId = GetValue(args, 0);
                string userId = GetValue(args, 1);
                string processId = GetValue(args, 2);
                string userLocation = GetValue(args, 3);
                bool wait= args.AsEnumerable().Any(a=> string.Compare("!", a)==0); 
                if (!string.IsNullOrEmpty(batchId) && !string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(processId))
                {
                    Assembly assembly = typeof(Program).Assembly; // in the same assembly!
                    CSTDProperties.PropertiesPath = CSTDStringUtil.GetApplicationResourcesPath;
                    CSTDMapper.SqlMapConfigLocation = "Resources/IBatisNetConfig/SqlMapReport.config";

                    //FID.Ridwan: 202605015
                    CSTDMapper.SqlSpexMapConfigLocation = "Resources/IBatisNetConfig/SqlSpexMap.config";
                    CSTDMapper.OracleSurroundingMapConfigLocation = "Resources/IBatisNetConfig/SqlSurroundingMap.config";
                    CSTDMapper.SqlIfastMapConfigLocation = "Resources/IBatisNetConfig/SqlIfastMap.config";
                    CSTDMapper.SqlIppcsMapConfigLocation = "Resources/IBatisNetConfig/SqlIppcsMap.config";

                    //Change File Log Location
                    XmlConfigurator.Configure();
                    log4net.Repository.Hierarchy.Hierarchy h = (log4net.Repository.Hierarchy.Hierarchy)LogManager.GetRepository();
                    //CSTDDBLogUtil.CreateStartLog(CSTDDBUtil.GetNonPooledConnection, processId, null, batchId, userId, "Start Batch Process");
                    //Remark By Fid)Ahmad
                    //28-09-2020
                    //CSTDDBLogUtil.CreateLogDetail(CSTDDBUtil.GetNonPooledConnection, processId, "MCSTSTD144I", new String[] { "Batch Execution" }, " Start Batch Excecution", userId);
                    // Create Log File By Function Id and Process Id
                    //foreach (IAppender a in h.Root.Appenders)
                    //{
                    //    if (a is FileAppender)
                    //    {
                    //        FileAppender fa = (FileAppender)a;
                    //        string sNowDate = CSTDDateUtil.GetCurrentDBDate().ToLongDateString();
                    //        // Programmatically set this to the desired location here
                    //        string FileLocationinWebConfig = fa.File;
                    //        string logFileLocation = FileLocationinWebConfig.Substring(0, FileLocationinWebConfig.LastIndexOf('\\')) + "\\Logs\\NSPBatch_" + batchId + "_" + processId + "_" + CSTDDateUtil.GetCurrentDBDate().ToString("yyyyMMddHHmmssfff") + ".log";// +_Project + "\\" + _CustomerName + "\\" + sNowDate + ".log";

                    //        fa.File = logFileLocation;
                    //        fa.ActivateOptions();
                    //        break;
                    //    }
                    //}

                    //log.Info("======================================================================================");
                    //log.Info("Start Executing Batch: " + batchId + ", Process ID: " + processId + ", Requested By: " + userId);

                    // string reportType = "Report." + "IPOMS" + "." + batchId + "." + batchId + "Main";// full name - i.e. with namespace (perhaps concatenate)
                    string batchType = batchId + "Main";
                    //log.Info(batchType);
                    Type type = getTypeByName(batchType)[0];

                    CSTDBaseReport report = (CSTDBaseReport)Activator.CreateInstance(type);

                    Dictionary<string, object> result = report.ExecuteReport(processId, batchId, userId, args, userLocation);

                    //log.Info("Finished Execute Report " + batchId);
                }
                else
                {
                    //log.Info("ERROR --> Execute Report " + (batchId ?? "") + " FAILED due to report argument is not setup properly!");
                    //log.Info("Function ID: " + batchId + ", Process ID: " + processId + ", Requested By: " + userId);
                }
                if (wait)
                {
                    Avait("DONE");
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
        private static string GetValue(string[] a, int i)
        {
            return (a != null && a.Length > i) ? a[i] : "";
        }

        private static void Avait(string m, int delayMillisecond=15000)
        {
            Console.Write(m);

            var timer = new Timer(Ano, null, delayMillisecond, Timeout.Infinite);
            while (!Console.KeyAvailable)
            {
                Console.Write(' ');
                Thread.Sleep(1000); // Sleep for a short amount of time to reduce CPU usage
            }

            timer.Dispose(); // Dispose the timer if the key was pressed
            Console.WriteLine("!");
        }

        private static void Ano(object state)
        {
            Console.WriteLine(".");
            Environment.Exit(0);
        }
    
    }
}
