using System.Collections.Generic;

namespace NSP.Models.NQC.PartDockMappingMaintenance
{
    public class PartDockMappingDownloadRequest : PartDockMappingSearch
    {
        public bool HasSearched { get; set; }
        public IList<PartDockMappingKey> SelectedKeys { get; set; }
    }
}