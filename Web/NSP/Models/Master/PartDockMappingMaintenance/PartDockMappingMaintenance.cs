using NSP.Commons.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NSP.Models.Master.PartDockMappingMaintenance
{
    public class PartDockMappingSearch : BaseModel
    {
        [StringLength(15)]
        public string PART_NO { get; set; }
        [StringLength(10)]
        public string SUPPLIER_CD { get; set; }
        [StringLength(1)]
        public string SUPPLIER_PLANT_CD { get; set; }
        [StringLength(10)]
        public string RECV_COMP_CD { get; set; }
        [StringLength(1)]
        public string RECV_COMP_PLANT_CD { get; set; }
        [StringLength(2)]
        public string RECV_DOCK_CD { get; set; }
    }

    public class PartDockMapping
    {
        public string PART_NO { get; set; }
        public string PART_NAME { get; set; }
        public string CAR_FAMILY_CD { get; set; }
        public string SUPPLIER_CD { get; set; }
        public string SUPPLIER_PLANT_CD { get; set; }
        public string SUPPLIER_NAME { get; set; }
        public string RECV_COMP_CD { get; set; }
        public string RECV_COMP_PLANT_CD { get; set; }
        public string RECV_DOCK_CD { get; set; }
        public string CREATED_BY { get; set; }
        public System.DateTime CREATED_DT { get; set; }
        public string CHANGED_BY { get; set; }
        public System.DateTime? CHANGED_DT { get; set; }
    }

    public class PartDockMappingOption
    {
        public string Code { get; set; }
        public string PlantCode { get; set; }
    }

    public class PartDockMappingKey
    {
        public string PART_NO { get; set; }
        public string RECV_COMP_PLANT_CD { get; set; }
    }

    public class PartDockMappingSearchResult
    {
        public IList<PartDockMapping> Rows { get; set; }
        public int TotalCount { get; set; }
    }
}