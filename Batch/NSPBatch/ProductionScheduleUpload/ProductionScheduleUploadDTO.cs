using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NSPBatch.ProductionScheduleUpload
{
	class ProductionScheduleUploadDTO
	{
		public int ProcessId { get; set; }
		public string UserId { get; set; }

		public string ErrFlag { get; set; }
		public int Result { get; set; }
	}
}
