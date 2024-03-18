
using NSP.Common.Validation;
using NSP.Commons.Models;
using System.ComponentModel;
using Toyota.Common.Download;

namespace NSP.Models.Common.SystemMasterMaintenance
{
    public class SystemMasterMaintenance : BaseModel
    {
        public string SEQ_NO { get; set; }
        [DisplayName("System Type")]
        [ConditionalAttribute(new string[] { "SaveAdd" }, typeof(Mandatory))]
        [ConditionalAttribute(new string[] { "SaveEdit" }, typeof(Mandatory))]
        public string SYSTEM_TYPE { get; set; }
        [DisplayName("System Code")]
        [ConditionalAttribute(new string[] { "SaveAdd" }, typeof(Mandatory))]
        [ConditionalAttribute(new string[] { "SaveEdit" }, typeof(Mandatory))]
        public string SYSTEM_CD { get; set; }

        [DisplayName("System Value")]
        [ConditionalAttribute(new string[] { "SaveAdd" }, typeof(Mandatory))]
        [ConditionalAttribute(new string[] { "SaveEdit" }, typeof(Mandatory))]
        public string SYSTEM_VALUE { get; set; }
        public string REMARK { get; set; }

        public int page { get; set; }
        public int pageSize { get; set; }

        public DownloadConfig DownloadConfig { get; set; }
    }
}