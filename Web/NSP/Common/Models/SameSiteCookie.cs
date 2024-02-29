using System.Web;

namespace NSP.Common.Models
{
    public static class SameSiteCookie
    {
        public static void SetSameSite(HttpCookie cookie, SameSiteMode sameSiteMode)
        {
            // Set the SameSite attribute for the cookie
            cookie.SameSite = sameSiteMode;
            cookie.Secure = true;
        }
    }

}
