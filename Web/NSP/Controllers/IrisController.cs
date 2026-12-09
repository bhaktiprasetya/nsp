using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Toyota.Common;
using Toyota.Common.Credential;
using Toyota.Common.Web.Platform;

namespace NSP.Controllers
{
    /// <summary>
    /// Jembatan embed IRIS (versi token-exchange).
    /// Menukar API key IRIS (rahasia, hanya di server NSP) menjadi JWT akses pendek
    /// atas nama user NSP yang SEDANG login, lalu mengembalikan URL iframe siap pakai.
    ///
    /// API key TIDAK pernah dikirim ke browser. Token di-mint lazy (saat user membuka
    /// chat), jadi tidak menambah latency ke setiap halaman.
    /// </summary>
    public class IrisController : Controller
    {
        [HttpGet]
        public ActionResult Token()
        {
            try
            {
                // User yang sedang login — dari TDK session lookup (pola sama dgn LoginValidateController)
                var lookup = Session["__tdk_Lookup__"] as ILookup;
                var currentUser = lookup != null ? lookup.Get<User>() : null;
                string userId = currentUser != null ? currentUser.Username : null;
                if (string.IsNullOrEmpty(userId))
                    return Json(new { error = "not-authenticated" }, JsonRequestBehavior.AllowGet);

                string baseUrl = (ConfigurationManager.AppSettings["Iris:BaseUrl"] ?? "").TrimEnd('/');
                string appId   = ConfigurationManager.AppSettings["Iris:AppId"] ?? "nsp-portal";
                string apiKey  = ConfigurationManager.AppSettings["Iris:ApiKey"] ?? "";
                string dbKey   = ConfigurationManager.AppSettings["Iris:DatabaseKey"] ?? "";

                if (string.IsNullOrEmpty(baseUrl) || string.IsNullOrEmpty(apiKey))
                    return Json(new { error = "not-configured" }, JsonRequestBehavior.AllowGet);

                // TLS 1.2 (default lama .NET Framework kadang masih SSL3/TLS1.0)
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string token = null;
                using (var http = new WebClient())
                {
                    http.Headers[HttpRequestHeader.ContentType] = "application/json";
                    http.Headers["X-Embed-Api-Key"] = apiKey;
                    var payload = new JavaScriptSerializer().Serialize(new
                    {
                        appId = appId,
                        userId = userId,
                        displayName = userId,
                        databaseKey = string.IsNullOrEmpty(dbKey) ? null : dbKey
                    });
                    string respJson = http.UploadString(baseUrl + "/api/Embed/token", "POST", payload);
                    var resp = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(respJson);
                    if (resp != null && resp.ContainsKey("token"))
                        token = Convert.ToString(resp["token"]);
                }

                if (string.IsNullOrEmpty(token))
                    return Json(new { error = "token-failed" }, JsonRequestBehavior.AllowGet);

                string src = baseUrl + "/embed/chat?app=" + Uri.EscapeDataString(appId)
                           + (string.IsNullOrEmpty(dbKey) ? "" : "&db=" + Uri.EscapeDataString(dbKey))
                           + "&token=" + Uri.EscapeDataString(token);

                return Json(new { src = src, origin = baseUrl }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("IRIS embed token error: " + ex);
                return Json(new { error = "exception" }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
