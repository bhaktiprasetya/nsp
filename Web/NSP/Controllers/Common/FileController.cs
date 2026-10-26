using NPOI.SS.Formula.Functions;
using NSP.Models.Common;
using ServiceStack.Text;
using System;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Web.Mvc;



namespace NSP.Controllers.Common
{
    [RoutePrefix("Common/File")]
    public class FileController : Controller
    {
        private static readonly string DownloadDirectory = GetDownloadDirectory();

        private static string GetDownloadDirectory()
        {
            var master = SystemMasterRepository.Instance.Search("0403", "PATH_DOWNLOAD");
            if (master == null)
                return @"D:\WEB-APL-HOME\APPLICATION-DATA\EA021-NSP\TEMP\0403";

            return master.SYSTEM_VALUE ?? @"D:\WEB-APL-HOME\APPLICATION-DATA\EA021-NSP\TEMP\0403";
        }

        private const int ExpiredMinutes = 60;

        [HttpGet]
        public ActionResult DownloadExcel(string file)
        {
            // Cleanup semua file expired di directory
            CleanupExpiredFiles();

            if (string.IsNullOrWhiteSpace(file))
                return HttpNotFound("File path is required.");

            if (!System.IO.File.Exists(file))
                return HttpNotFound("File not found.");

            string contentType =
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            string fileName = Path.GetFileName(file);

            byte[] fileBytes;

            try
            {
                fileBytes = System.IO.File.ReadAllBytes(file);
            }
            catch (IOException ex)
            {
                return new HttpStatusCodeResult(
                    500,
                    "Unable to read file: " + ex.Message
                );
            }

            // Hapus file setelah berhasil dibaca.
            TryDeleteFile(file);

            return File(
                fileBytes,
                contentType,
                fileName
            );
        }

        [HttpGet]
        public ActionResult Download(string file)
        {
            // Cleanup semua file expired di directory
            CleanupExpiredFiles();

            if (string.IsNullOrWhiteSpace(file))
                return HttpNotFound("File path is required.");

            if (!System.IO.File.Exists(file))
                return HttpNotFound("File not found.");

            byte[] fileBytes;
            string fileName = Path.GetFileName(file);

            try
            {
                fileBytes = System.IO.File.ReadAllBytes(file);
            }
            catch (IOException ex)
            {
                return new HttpStatusCodeResult(
                    500,
                    "Unable to read file: " + ex.Message
                );
            }

            // Hapus file setelah berhasil dibaca.
            TryDeleteFile(file);

            return File(
                fileBytes,
                System.Net.Mime.MediaTypeNames.Application.Octet,
                fileName
            );
        }

        /// <summary>
        /// Menghapus semua file yang sudah expired
        /// di DownloadDirectory.
        /// </summary>
        private void CleanupExpiredFiles()
        {
            try
            {
                if (!Directory.Exists(DownloadDirectory))
                    return;

                DateTime expiredBefore =
                    DateTime.Now.AddMinutes(-ExpiredMinutes);

                string[] files =
                    Directory.GetFiles(
                        DownloadDirectory,
                        "*",
                        SearchOption.TopDirectoryOnly
                    );

                foreach (string filePath in files)
                {
                    try
                    {
                        FileInfo fileInfo = new FileInfo(filePath);

                        // Gunakan LastWriteTime sebagai waktu expiry.
                        if (fileInfo.LastWriteTime < expiredBefore)
                        {
                            TryDeleteFile(filePath);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.TraceError(
                            "Failed to process expired file '{0}'. Error: {1}",
                            filePath,
                            ex
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                // Cleanup failure tidak boleh membuat
                // proses download gagal.
                System.Diagnostics.Trace.TraceError(
                    "Failed to cleanup expired files in '{0}'. Error: {1}",
                    DownloadDirectory,
                    ex
                );
            }
        }

        /// <summary>
        /// Delete file dengan aman.
        /// </summary>
        private void TryDeleteFile(string filePath)
        {
            try
            {
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            catch (IOException ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Failed to delete file '{0}'. Error: {1}",
                    filePath,
                    ex
                );
            }
            catch (UnauthorizedAccessException ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Access denied while deleting file '{0}'. Error: {1}",
                    filePath,
                    ex
                );
            }
        }
    }
}