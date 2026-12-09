using NSP.Common.Validation;
using NSP.Commons.Models;
using System;
using System.ComponentModel;

namespace NSP.Models.Master.StockTakingPeriodMaintenance
{
    public class StockTakingPeriodMaintenance : BaseModel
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

        public string DATE_PARAM { get; set; }
    }
}
