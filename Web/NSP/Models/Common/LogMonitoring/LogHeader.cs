using NSP.Commons.Models;
using System;
using Toyota.Common.Download;

namespace NSP.Models.Common.LogMonitoring
{
    public class LogHeader : BaseModel
    {
        //
        public string processId { get; set; }
        public string logDateFrom { get; set; }
        public string logDateTo { get; set; }
        public string functionId { get; set; }
        public string moduleId { get; set; }
        public string processSts { get; set; }
        public string userId { get; set; }

        public string SEQ_NO { get; set; }
        public string PROCESS_ID { get; set; }
        public string MODULE_ID { get; set; }
        public string FUNCTION_ID { get; set; }
        public string MODULE_NM { get; set; }
        public string FUNCTION_NM { get; set; }
        public string PROCESS_STS { get; set; }
        public string USER_ID { get; set; }
        public string READ_FLAG { get; set; }
        public string REMARK { get; set; }
        public int CNT { get; set; }

        public int page { get; set; }

        public int pageSize { get; set; }

        public string type { get; set; }

        public DateTime? START_DT { get; set; }
        public DateTime? END_DT { get; set; }

        public DownloadConfig DownloadConfig { get; set; }
    }
}