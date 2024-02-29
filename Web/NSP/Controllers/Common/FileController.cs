using NSP.Models.Common;
using NSP.Models.Common.LogMonitoring;
using System;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Toyota.Common.Credential;
using Toyota.Common.Download;

namespace NSP.Controllers.Common
{
    [RoutePrefix("File")]
    public class FileController : Controller
    {
        [HttpGet]
        public ActionResult DownloadExcel(string file)
        {
            if (!System.IO.File.Exists(file))
                return Content($"File {file} not found");
            string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            return File(file, contentType, Path.GetFileName(file));
        }

        [HttpGet]
        public ActionResult Download(string file)
        {
            if (!System.IO.File.Exists(file))
                return Content($"File {file} not found");
            byte[] fileBytes = System.IO.File.ReadAllBytes(file);
            string fileName = Path.GetFileName(file);
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }
    }
}