using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NSPBatch.PartMasterMaintenanceUpload
{
    class PartMasterMaintenanceUploadDTO
    {
        public int ProcessId { get; set; }
        public string UserId { get; set; }

        public string ErrFlag { get; set; }
        public int Result { get; set; }
    }
}
