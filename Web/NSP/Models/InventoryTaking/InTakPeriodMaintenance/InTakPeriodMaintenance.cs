
using NSP.Common.Validation;
using NSP.Commons.Models;
using System;
using System.ComponentModel;
using Toyota.Common.Download;

namespace NSP.Models.InventoryTaking.InTakPeriodMaintenance
{
    public class InTakPeriodMaintenance : BaseModel
    {
        public string SEQ_NO { get; set; }
        [DisplayName("Intak Period")]
        [ConditionalAttribute(new string[] { "SaveAdd" }, typeof(Mandatory))]
        [ConditionalAttribute(new string[] { "SaveEdit" }, typeof(Mandatory))]
        public string INTAK_PERIOD { get; set; }
        public DateTime? DATE_FROM { get; set; }

        public DateTime? DATE_TO { get; set; }

        [DisplayName("Date From")]
        [ConditionalAttribute(new string[] { "SaveAdd" }, typeof(Mandatory))]
        [ConditionalAttribute(new string[] { "SaveEdit" }, typeof(Mandatory))]
        public string DATE_FROM_CRUD { get; set; }
        [DisplayName("Date To")]
        [ConditionalAttribute(new string[] { "SaveAdd" }, typeof(Mandatory))]
        [ConditionalAttribute(new string[] { "SaveEdit" }, typeof(Mandatory))]
        public string DATE_TO_CRUD { get; set; }
        public string DATE_FROM_PARAM { get; set; }
        public string DATE_TO_PARAM { get; set; }
        public string DATE_PARAM { get; set; }
        public int page { get; set; }
        public int pageSize { get; set; }

        public DownloadConfig DownloadConfig { get; set; }
    }
}