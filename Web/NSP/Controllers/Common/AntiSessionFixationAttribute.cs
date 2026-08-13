using System;
using System.Web;
using System.Web.Mvc;
using Toyota.Common;
using Toyota.Common.Configuration;
using Toyota.Common.Credential;
using Toyota.Common.Web.Platform;

public class AntiSessionFixationAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext filterContext)
    {
        // 1. Abaikan pengecekan jika user sedang mengakses halaman Login / Auth
        // (Mencegah infinite loop redirect)
        string actionName = filterContext.ActionDescriptor.ActionName.ToLower();
        string controllerName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName.ToLower();

        if ((controllerName.Contains("login") || actionName.Contains("login") || actionName == "auth" || actionName == "logout") && actionName != "validatelogin")
        {
            base.OnActionExecuting(filterContext);
            return;
        }

        // 2. Cast controller yang sedang diakses ke PageController
        HttpContextBase httpContext = filterContext.HttpContext;
        var session = httpContext.Session;

        if (session != null)
        {
            // Cek apakah user sudah login. 
            // Kita gunakan universal session key atau framework lookup jika ada.
            // Sesuai framework Toyota.Common, biasanya data User disimpan di session/lookup.
            // Kita bisa cek apakah session memiliki tanda user aktif (misal dari base.Lookup atau session key tertentu).

            bool isLoggedIn = false;

            // Cek jika framework Anda menyimpan user di session atau kita bisa cek objek session langsung
            // Jika Anda menggunakan framework Toyota.Common, kita bisa coba ambil dari session lookup jika ada,
            // atau buat penanda khusus (misal session flag saat login berhasil).

            // Contoh pengecekan universal berdasarkan token atau penanda login di session:
            string sessionToken = session["Session_Id"] as string;

            if (!string.IsNullOrEmpty(sessionToken))
            {
                isLoggedIn = true;
            }

            if (isLoggedIn)
            {
                // Ambil token dari Cookie Browser
                HttpCookie cookieToken = httpContext.Request.Cookies["Session_Id"];

                // 3. Validasi: Jika Session Token kosong, Cookie tidak ada, atau nilainya BERBEDA
                if (string.IsNullOrEmpty(sessionToken) || cookieToken == null || sessionToken != cookieToken.Value)
                {
                    // === INDIKASI SESSION FIXATION DETECTED ===

                    // Hancurkan Session
                    session.Clear();
                    session.Abandon();

                    // Hapus cookie yang mencurigakan dari browser
                    if (cookieToken != null)
                    {
                        cookieToken.Expires = DateTime.Now.AddDays(-1);
                        httpContext.Response.Cookies.Add(cookieToken);
                    }

                    // Redirect paksa ke halaman Login secara dinamis
                    string baseUrl = httpContext.Request.Url.GetLeftPart(UriPartial.Authority) + httpContext.Request.ApplicationPath.TrimEnd('/');
                    string loginUrl = baseUrl + "/" + ApplicationSettings.Instance.Security.LoginController;

                    filterContext.Result = new RedirectResult(loginUrl);
                    return; // Hentikan eksekusi action lebih lanjut
                }
            }
        }

        // Jika aman, lanjutkan eksekusi
        base.OnActionExecuting(filterContext);
    }
}