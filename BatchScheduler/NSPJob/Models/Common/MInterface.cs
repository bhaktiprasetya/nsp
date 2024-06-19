namespace NSPJob.Models.Common
{
    public class MInterface
    {
        public string? INTERFACE_NAME { get; set; }
        public string? FILE_ID { get; set; }
        public string? FTP { get; set; }
        public string? USERNAME_FTP { get; set; }
        public string? PASSWORD_FTP { get; set; }
        public string? PATH_SUCCES_FTP { get; set; }
        public string? USERNAME_DB_SERVER { get; set; }
        public string? PASSWORD_DB_SERVER { get; set; }
        public string? DB_NAME { get; set; }
        public string? PATH_TEMP_DB { get; set; }
        public string? PATH_CREATE_DB { get; set; }
        public string? PATH_SEND_DB { get; set; }
        public string? PATH_SUCCES_DB { get; set; }
        public string? PATH_ERROR_DB { get; set; }

    }
}
