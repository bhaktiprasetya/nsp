using System;
using System.Collections.Generic;
using NSP.Models.Common;

namespace NSP.Models.Master.CrossDockPartMaster
{
    public class CrossDockPart
    {
        public string PART_NO { get; set; }
        public string PART_NAME { get; set; }
        public string PERIOD { get; set; }
        // Derived from PERIOD (YYYYMM) as the first day of that month when saving.
        public DateTime? EFFECTIVE_START_DATE { get; set; }
        public decimal? MIN_MAD { get; set; }
        // SQL NUMERIC(8,0) values are returned as Decimal by the database provider.
        public decimal? PCS_CASE { get; set; }
        public decimal? MAX_CASE_DAY { get; set; }
        public decimal? TOTAL_PCS_DAY { get; set; }
        public string PART_STATUS { get; set; }
        public string PART_STATUS_DESC { get; set; }
        public string CREATED_BY { get; set; }
        public DateTime? CREATED_DT { get; set; }
        public string CHANGED_BY { get; set; }
        public DateTime? CHANGED_DT { get; set; }
    }

    public class CrossDockDestination
    {
        public string PART_NO { get; set; }
        public string PART_NAME { get; set; }
        public string PERIOD { get; set; }
        public decimal? PCS_CASE { get; set; }
        public decimal? MAX_CASE_DAY { get; set; }
        public decimal? TOTAL_PCS_DAY { get; set; }
        public decimal? ALLOCATED_CASE_DAY { get; set; }
        public string DEST_CODE { get; set; }
        public string DESTINATION_NAME_ENG { get; set; }
        public string ORDER_TYPE { get; set; }
        public string ORIGINAL_ORDER_TYPE { get; set; }
        public decimal? CASE_DAY { get; set; }
        public decimal? PCS_DAY { get; set; }
        public decimal? PERCENTAGE { get; set; }
        public string SYNC_STATUS { get; set; }
        public string SYNC_STATUS_DESC { get; set; }
        public string CREATED_BY { get; set; }
        public DateTime? CREATED_DT { get; set; }
        public string CHANGED_BY { get; set; }
        public DateTime? CHANGED_DT { get; set; }
        public bool IS_EDIT { get; set; }
    }

    public class CrossDockPartHistory
    {
        public string PART_NO { get; set; }
        public string EVENT_TYPE { get; set; }
        public string SOURCE { get; set; }
        public string FIELD_NAME { get; set; }
        public string OLD_VALUE { get; set; }
        public string NEW_VALUE { get; set; }
        public string CREATED_BY { get; set; }
        public DateTime? CREATED_DT { get; set; }
    }

    public class CrossDockPartHistorySearch
    {
        public string PART_NO { get; set; }
        public string PERIOD { get; set; }
    }

    public class CrossDockPartMasterViewModel
    {
        public CrossDockPartMasterViewModel()
        {
            Parts = new List<CrossDockPart>();
            Destinations = new List<CrossDockDestination>();
            PartStatuses = new List<ComboboxModel>();
            SyncStatuses = new List<ComboboxModel>();
            OrderTypes = new List<ComboboxModel>();
            DestinationOptions = new List<ComboboxModel>();
        }

        public IList<CrossDockPart> Parts { get; set; }
        public IList<CrossDockDestination> Destinations { get; set; }
        public IList<ComboboxModel> PartStatuses { get; set; }
        public IList<ComboboxModel> SyncStatuses { get; set; }
        public IList<ComboboxModel> OrderTypes { get; set; }
        public IList<ComboboxModel> DestinationOptions { get; set; }
        public int PartCount { get; set; }
        public int DestinationCount { get; set; }
    }

    public class CrossDockPartSearch
    {
        public string PART_NO { get; set; }
        public string PART_NAME { get; set; }
        public string PERIOD { get; set; }
        public string PART_STATUS { get; set; }
        public string SELECTED_KEYS { get; set; }
        public int page { get; set; }
        public int pageSize { get; set; }
    }

    public class CrossDockDestinationSearch
    {
        public string PERIOD { get; set; }
        public string PART_NO { get; set; }
        public string SYNC_STATUS { get; set; }
        public string SELECTED_KEYS { get; set; }
        public int page { get; set; }
        public int pageSize { get; set; }
    }
}
