using System;
using Toyota.Common.Download;

namespace NSP.Models.Common.LogMonitoring
{
    public class LogDetail
    {
        public string processId { get; set; }
        public string msgType { get; set; }
        public string seq { get; set; }
        public string PROCESS_ID { get; set; }
        public string SEQ_NO { get; set; }
        public DateTime? ERR_DT { get; set; }
        public string LOC { get; set; }
        public string USER_ID { get; set; }
        public string MSG_ID { get; set; }
        public string MSG_TYPE { get; set; }
        public string MSG_TEXT { get; set; }
        public int CNT { get; set; }

        public int page { get; set; }

        public int pageSize { get; set; }

        public DownloadConfig DownloadConfig { get; set; }

        public static string DefaultDateFormat => "dd-MM-yyyy";
    }
}