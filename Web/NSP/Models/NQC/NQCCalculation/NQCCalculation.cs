using NSP.Commons.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NSP.Models.NQC.NQCCalculation
{
	public class NQCCalculationSearch : BaseModel
	{
		//IPPCS
		public string PACK_MONTH { get; set; }
		public string SUPPLIER { get; set; }
		public string COMP_CD { get; set; }
		public string DOCK_CD { get; set; }
		public string PART_NO { get; set; }

		//NQC
		public string DAILY_QTY_START_DT { get; set; }
		public string PNO { get; set; }
		public string CAR_FAMILY_CD { get; set; }
		public string MATCHING_KEY_DOCK { get; set; }

		public string SYSTEM { get; set; }

		// Additional properties that might be sent by CRUD framework
		public int page { get; set; }
		public int pageSize { get; set; }
		public string dataSort { get; set; }
		public string dataFilter { get; set; }
		public string TypeKey { get; set; }
		public string Sort { get; set; }
		public string file { get; set; }  // Add this property to handle file input from frontend
	}

	public class NQCCalculationIPPCS : BaseModel
	{
		public string COMP_CD { get; set; }
		public string DOCK_CD { get; set; }
		public string R_PLANT_CD { get; set; }
		public string SUPPLIER { get; set; }
		public string SUPPLIER_NAME { get; set; }
		public string PACK_MONTH { get; set; }
		public string PART_NO { get; set; }
		public string PART_NAME { get; set; }
		public string CAR_CD { get; set; }
		public string N_VOLUME { get; set; }
		public string N_1_VOLUME { get; set; }
		public string N_2_VOLUME { get; set; }
		public string N_3_VOLUME { get; set; }
		public string SEND_FLAG_TO_IPPCS { get; set; }

	}

	public class NQCCalculationNQC : BaseModel
	{
		public string PNO { get; set; }
		public string MATCHING_KEY_DOCK { get; set; }
		public string SOURCE_CD { get; set; }
		public string SS_NO { get; set; }
		public string CAR_FAMILY_CD { get; set; }
		public string DAILY_QTY_START_DT { get; set; }
		public string QTY_DAY_M1 { get; set; }
		public string QTY_DAY_M2 { get; set; }
		public string QTY_DAY_M3 { get; set; }
		public string SEND_FLAG_TO_NQC { get; set; }
	}
}