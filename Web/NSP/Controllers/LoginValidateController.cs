using NSP.Models.Common;
using NSP.Models.Common.LogMonitoring;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Toyota.Common.Download;
using NPOI.SS.UserModel;
using Toyota.Common.Credential;
using Toyota.Common.Web.Platform;
using NSP.Commons.Models;
using System.Web;
using NPOI.HSSF.UserModel;
using NSP.Controllers.Common;
using NSP.Common;
using Toyota.Common;

namespace NSP.Controllers
{
    public class LoginValidateController : Controller
    {

        public const String _LoginValidateControllerController = "/LoginValidateController/";
        public const String _ValidateLogin = _LoginValidateControllerController + "ValidateLogin";



        public string ValidateLogin()
        {
            string MaxTimeOut = Constant.MaxTimeOut;

            int IdleTimeoutSecond = Int32.Parse(MaxTimeOut);
         
            try
            {

                    if (Session != null)
                    {
                        ILookup Lookup = (ILookup)Session["__tdk_Lookup__"];
                        if (Lookup != null)
                        {

                            User currentUser = Lookup.Get<User>();
                            if (currentUser != null)
                            {
                                DateTime LastActiveTime = (DateTime)(Session?["LastActiveTime"] ?? DateTime.Now);

                                TimeSpan idleTime = DateTime.Now - LastActiveTime;

                                if (idleTime.TotalSeconds > IdleTimeoutSecond)
                                {
                                    return "error";
                                }
                                //else
                                //{
                                //    if (Session["LastActiveTime"] != null)
                                //    {
                                //        Session["LastActiveTime"] = DateTime.Now;
                                //    }
                                //}
                            }
                        }
                    }

            }
            catch
            {

            }

            return "success";
        }


    }
}
