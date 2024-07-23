using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NSPBatch.SubManifestUpload
{
    class SubManifestUploadDTO
    {
        public int ProcessId { get; set; }
        public string UserId { get; set; }

        public string SupplierId { get; set; }

        public string ErrFlag { get; set; }
        public int Result { get; set; }
    }
}
