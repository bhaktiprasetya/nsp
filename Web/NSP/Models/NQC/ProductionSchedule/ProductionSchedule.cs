using NSP.Commons.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NSP.Models.NQC.ProductionSchedule
{
	public class ProductionScheduleSearch : BaseModel
	{
		public string PROD_MONTH { get; set; }
		public string PLANT_CD { get; set; }

		// Additional properties that might be sent by CRUD framework
		public int page { get; set; }
		public int pageSize { get; set; }
		public string dataSort { get; set; }
		public string dataFilter { get; set; }
		public string TypeKey { get; set; }
		public string Sort { get; set; }
		public string file { get; set; }  // Add this property to handle file input from frontend
	}

	public class ProductionSchedule : BaseModel
	{
		public int SEQ_NO { get; set; }
		public string PART_NO { get; set; }
		public string PART_NAME { get; set; }
		public string PROD_MONTH { get; set; }
		public string PLANT_CD { get; set; }
		public string SOURCE_TYPE { get; set; }
		public string PROD_PURPOSE_CD { get; set; }
		public string SLOC_CD { get; set; }
		public int TOTAL_ORDER { get; set; }
		public int TOTAL_QUANTITY { get; set; }
		public int D1 { get; set; }
		public int D2 { get; set; }
		public int D3 { get; set; }
		public int D4 { get; set; }
		public int D5 { get; set; }
		public int D6 { get; set; }
		public int D7 { get; set; }
		public int D8 { get; set; }
		public int D9 { get; set; }
		public int D10 { get; set; }
		public int D11 { get; set; }
		public int D12 { get; set; }
		public int D13 { get; set; }
		public int D14 { get; set; }
		public int D15 { get; set; }
		public int D16 { get; set; }
		public int D17 { get; set; }
		public int D18 { get; set; }
		public int D19 { get; set; }
		public int D20 { get; set; }
		public int D21 { get; set; }
		public int D22 { get; set; }
		public int D23 { get; set; }
		public int D24 { get; set; }
		public int D25 { get; set; }
		public int D26 { get; set; }
		public int D27 { get; set; }
		public int D28 { get; set; }
		public int D29 { get; set; }
		public int D30 { get; set; }
		public int D31 { get; set; }
	}
}