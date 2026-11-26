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
		public string D_ID { get; set; }
		public string VERS { get; set; }
		public string REV_NO { get; set; }
		public string COMP_CD { get; set; }
		public string R_PLANT_CD { get; set; }
		public string DOCK_CD { get; set; }
		public string SUPPLIER_CD { get; set; }
		public string S_PLANT_CD { get; set; }
		public string SHIP_CD { get; set; }
		public string ORD_TYPE { get; set; }
		public string PACK_MONTH { get; set; }
		public string CAR_CD { get; set; }
		public string REX_CD { get; set; }
		public string SRC { get; set; }
		public string PART_NO { get; set; }
		public string ORDER_TYPE { get; set; }
		public string ORDER_LOT_SZ { get; set; }
		public string KANBAN_NUMBER { get; set; }
		public string N_VOLUME { get; set; }
		public string AICO_CEPT { get; set; }
		public string N_1_VOLUME { get; set; }
		public string AICO_CEPT1 { get; set; }
		public string N_2_VOLUME { get; set; }
		public string AICO_CEPT2 { get; set; }
		public string N_3_VOLUME { get; set; }
		public string AICO_CEPT3 { get; set; }
		public string N_D01 { get; set; }
		public string N_D02 { get; set; }
		public string N_D03 { get; set; }
		public string N_D04 { get; set; }
		public string N_D05 { get; set; }
		public string N_D06 { get; set; }
		public string N_D07 { get; set; }
		public string N_D08 { get; set; }
		public string N_D09 { get; set; }
		public string N_D10 { get; set; }
		public string N_D11 { get; set; }
		public string N_D12 { get; set; }
		public string N_D13 { get; set; }
		public string N_D14 { get; set; }
		public string N_D15 { get; set; }
		public string N_D16 { get; set; }
		public string N_D17 { get; set; }
		public string N_D18 { get; set; }
		public string N_D19 { get; set; }
		public string N_D20 { get; set; }
		public string N_D21 { get; set; }
		public string N_D22 { get; set; }
		public string N_D23 { get; set; }
		public string N_D24 { get; set; }
		public string N_D25 { get; set; }
		public string N_D26 { get; set; }
		public string N_D27 { get; set; }
		public string N_D28 { get; set; }
		public string N_D29 { get; set; }
		public string N_D30 { get; set; }
		public string N_D31 { get; set; }
		public string N_1_D01 { get; set; }
		public string N_1_D02 { get; set; }
		public string N_1_D03 { get; set; }
		public string N_1_D04 { get; set; }
		public string N_1_D05 { get; set; }
		public string N_1_D06 { get; set; }
		public string N_1_D07 { get; set; }
		public string N_1_D08 { get; set; }
		public string N_1_D09 { get; set; }
		public string N_1_D10 { get; set; }
		public string N_1_D11 { get; set; }
		public string N_1_D12 { get; set; }
		public string N_1_D13 { get; set; }
		public string N_1_D14 { get; set; }
		public string N_1_D15 { get; set; }
		public string N_1_D16 { get; set; }
		public string N_1_D17 { get; set; }
		public string N_1_D18 { get; set; }
		public string N_1_D19 { get; set; }
		public string N_1_D20 { get; set; }
		public string N_1_D21 { get; set; }
		public string N_1_D22 { get; set; }
		public string N_1_D23 { get; set; }
		public string N_1_D24 { get; set; }
		public string N_1_D25 { get; set; }
		public string N_1_D26 { get; set; }
		public string N_1_D27 { get; set; }
		public string N_1_D28 { get; set; }
		public string N_1_D29 { get; set; }
		public string N_1_D30 { get; set; }
		public string N_1_D31 { get; set; }
		public string SYSTEM_DATE { get; set; }
		public string SYSTEM_DATE_STR { get; set; }
		public string SERIES { get; set; }
		public string LIFE_CYCLE { get; set; }
		public string B_A_SIGN { get; set; }
		public string B_A_QUANTITY { get; set; }
		public string R_U_PREVIOUS { get; set; }
		public string R_U_PRESENT { get; set; }
		public string SUPPLIER_NAME { get; set; }
		public string PART_NAME { get; set; }
		public string DUMMY { get; set; }
		public string TERM { get; set; }
		public string SEND_FLAG_TO_IPPCS { get; set; }
		public string CREATED_DT_STR { get; set; }
		public string CREATED_BY { get; set; }
		public string CHANGED_DT_STR { get; set; }
		public string CHANGED_BY { get; set; }

		public string SUPPLIER { get; set; }
		public string DOCK_CD_OLD { get; set; }
		public string CAR_CD_OLD { get; set; }
	}

	public class NQCCalculationNQC : BaseModel
	{
		public string DATA_ID { get; set; }
		public string NQC_CD { get; set; }
		public string RECORD_CD { get; set; }
		public string USER_CD { get; set; }
		public string CAR_FAMILY_CD { get; set; }
		public string SS_NO { get; set; }
		public string BASIC { get; set; }
		public string PNO { get; set; }
		public string PART_SFX { get; set; }
		public string SOURCE_CD { get; set; }
		public string MATCHING_KEY_DOCK { get; set; }
		public string PROD_ROUTING { get; set; }
		public string FINAL_ROUTING { get; set; }
		public string ROUTING_ATTRIBUTE { get; set; }
		public string ID_LINE { get; set; }
		public string HIKIATE_ID_LINE { get; set; }
		public string DST { get; set; }
		public string PARTS_ORD_CONDITION { get; set; }
		public string SHIPPING_PARTS_FLAG { get; set; }
		public string OWNERSHIP_COMPANY { get; set; }
		public string REPRESENTATIVE_PNO_FLAG { get; set; }
		public string OFF_OPTION_CD { get; set; }
		public string PROD_PLAN_TYPE { get; set; }
		public string NQC_COMPANY_CD { get; set; }
		public string IED_FLAG { get; set; }
		public string UNIT_STS_CD { get; set; }
		public string UNIT_LINE_CD { get; set; }
		public string FREE_AREA_DUMMY { get; set; }
		public string DAILY_QTY_START_DT { get; set; }
		public string DAILY_QTY_RANGE { get; set; }
		public string SIGN_01 { get; set; }
		public string QTY_DAY_01 { get; set; }
		public string SIGN_02 { get; set; }
		public string QTY_DAY_02 { get; set; }
		public string SIGN_03 { get; set; }
		public string QTY_DAY_03 { get; set; }
		public string SIGN_04 { get; set; }
		public string QTY_DAY_04 { get; set; }
		public string SIGN_05 { get; set; }
		public string QTY_DAY_05 { get; set; }
		public string SIGN_06 { get; set; }
		public string QTY_DAY_06 { get; set; }
		public string SIGN_07 { get; set; }
		public string QTY_DAY_07 { get; set; }
		public string SIGN_08 { get; set; }
		public string QTY_DAY_08 { get; set; }
		public string SIGN_09 { get; set; }
		public string QTY_DAY_09 { get; set; }
		public string SIGN_10 { get; set; }
		public string QTY_DAY_10 { get; set; }
		public string SIGN_11 { get; set; }
		public string QTY_DAY_11 { get; set; }
		public string SIGN_12 { get; set; }
		public string QTY_DAY_12 { get; set; }
		public string SIGN_13 { get; set; }
		public string QTY_DAY_13 { get; set; }
		public string SIGN_14 { get; set; }
		public string QTY_DAY_14 { get; set; }
		public string SIGN_15 { get; set; }
		public string QTY_DAY_15 { get; set; }
		public string SIGN_16 { get; set; }
		public string QTY_DAY_16 { get; set; }
		public string SIGN_17 { get; set; }
		public string QTY_DAY_17 { get; set; }
		public string SIGN_18 { get; set; }
		public string QTY_DAY_18 { get; set; }
		public string SIGN_19 { get; set; }
		public string QTY_DAY_19 { get; set; }
		public string SIGN_20 { get; set; }
		public string QTY_DAY_20 { get; set; }
		public string SIGN_21 { get; set; }
		public string QTY_DAY_21 { get; set; }
		public string SIGN_22 { get; set; }
		public string QTY_DAY_22 { get; set; }
		public string SIGN_23 { get; set; }
		public string QTY_DAY_23 { get; set; }
		public string SIGN_24 { get; set; }
		public string QTY_DAY_24 { get; set; }
		public string SIGN_25 { get; set; }
		public string QTY_DAY_25 { get; set; }
		public string SIGN_26 { get; set; }
		public string QTY_DAY_26 { get; set; }
		public string SIGN_27 { get; set; }
		public string QTY_DAY_27 { get; set; }
		public string SIGN_28 { get; set; }
		public string QTY_DAY_28 { get; set; }
		public string SIGN_29 { get; set; }
		public string QTY_DAY_29 { get; set; }
		public string SIGN_30 { get; set; }
		public string QTY_DAY_30 { get; set; }
		public string SIGN_31 { get; set; }
		public string QTY_DAY_31 { get; set; }
		public string CYCLE_FLAG { get; set; }
		public string TTL_QTY_DAY_START_DT { get; set; }
		public string TTL_QTY_DAY_RANGE { get; set; }
		public string SIGN_M1 { get; set; }
		public string QTY_DAY_M1 { get; set; }
		public string SIGN_M2 { get; set; }
		public string QTY_DAY_M2 { get; set; }
		public string SIGN_M3 { get; set; }
		public string QTY_DAY_M3 { get; set; }
		public string PACKING_PLANT_CD { get; set; }
		public string INTEGRATED_CAR_FAMILY_CD { get; set; }
		public string DUMMY { get; set; }
		public string TERMINATION_CD { get; set; }
		public string USAGE_CD { get; set; }
		public string FILTERED_CD { get; set; }
		public string DOCK_CD_ASSGNMT_FLAG { get; set; }
		public string VERSION { get; set; }
		public string SEND_FLAG_TO_NQC { get; set; }
		public string CREATED_BY { get; set; }
		public string CREATED_DT_STR { get; set; }
		public string CHANGED_BY { get; set; }
		public string CHANGED_DT_STR { get; set; }

		public string DOCK_CD_OLD { get; set; }
		public string CAR_CD_OLD { get; set; }
	}
}
