using System;
using System.Collections.Generic;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.NQC.NQCCalculation
{
	public class NQCCalculationRepository
	{
		#region Singleton
		private static readonly NQCCalculationRepository instance = new NQCCalculationRepository();
		static NQCCalculationRepository()
		{

		}
		private NQCCalculationRepository()
		{

		}
		public static NQCCalculationRepository Instance
		{
			get
			{
				return instance;
			}
		}
		#endregion

		public IList<NQCCalculationIPPCS> SearchIPPCS(NQCCalculationSearch param, long rowStart, long rowEnd)
		{
			IDBContext db = DatabaseManager.Instance.GetContext();
			IList<NQCCalculationIPPCS> Result;
			try
			{
				dynamic args = new
				{
					param.PACK_MONTH,
					param.SYSTEM,
					param.SUPPLIER,
					param.COMP_CD,
					param.DOCK_CD,
					param.PART_NO,
					RowStart = rowStart,
					RowEnd = rowEnd

				};

				Result = db.Fetch<NQCCalculationIPPCS>("NQC/NQCCalculation/SearchIPPCS", args);
			}
			finally
			{
				db.Close();
			}
			return Result;
		}

		public int CountIPPCS(NQCCalculationSearch param)
		{
			IDBContext db = DatabaseManager.Instance.GetContext();
			int result;
			try
			{
				result = db.SingleOrDefault<int>("NQC/NQCCalculation/CountIPPCS",
				new
				{
					param.PACK_MONTH,
					param.SYSTEM,
					param.SUPPLIER,
					param.COMP_CD,
					param.DOCK_CD,
					param.PART_NO
				});
			}
			finally
			{
				db.Close();
			}
			return result;
		}

		public IList<NQCCalculationNQC> SearchNQC(NQCCalculationSearch param, long rowStart, long rowEnd)
		{
			IDBContext db = DatabaseManager.Instance.GetContext();
			IList<NQCCalculationNQC> Result;
			try
			{
				dynamic args = new
				{
					param.DAILY_QTY_START_DT,
					param.SYSTEM,
					param.PNO,
					param.CAR_FAMILY_CD,
					param.MATCHING_KEY_DOCK,
					RowStart = rowStart,
					RowEnd = rowEnd

				};

				Result = db.Fetch<NQCCalculationNQC>("NQC/NQCCalculation/SearchNQC", args);
			}
			finally
			{
				db.Close();
			}
			return Result;
		}

		public int CountNQC(NQCCalculationSearch param)
		{
			IDBContext db = DatabaseManager.Instance.GetContext();
			int result;
			try
			{
				result = db.SingleOrDefault<int>("NQC/NQCCalculation/CountNQC",
				new
				{
					param.DAILY_QTY_START_DT,
					param.SYSTEM,
					param.PNO,
					param.CAR_FAMILY_CD,
					param.MATCHING_KEY_DOCK,
				});
			}
			finally
			{
				db.Close();
			}
			return result;
		}

		public List<dynamic> SaveEditIPPCS(NQCCalculationIPPCS obj, string userid)
		{
			List<dynamic> result;
			IDBContext db = DatabaseManager.Instance.GetContext();
			try
			{
				dynamic args = new
				{
					obj.COMP_CD,
					obj.DOCK_CD,
					obj.SUPPLIER,
					obj.PACK_MONTH,
					obj.PART_NO,
					obj.CAR_CD,
					obj.N_VOLUME,
					obj.N_1_VOLUME,
					obj.N_2_VOLUME,
					obj.N_3_VOLUME,
					USER_ID = userid,
					obj.DOCK_CD_OLD,
					obj.CAR_CD_OLD
				};
				result = db.Fetch<dynamic>("NQC/NQCCalculation/SaveEditIPPCS", args);
			}
			finally
			{
				db.Close();
			}
			return result;
		}

		public List<dynamic> SaveEditNQC(NQCCalculationNQC obj, string userid)
		{
			List<dynamic> result;
			IDBContext db = DatabaseManager.Instance.GetContext();
			try
			{
				dynamic args = new
				{
					obj.PNO,
					obj.MATCHING_KEY_DOCK,
					obj.DAILY_QTY_START_DT,
					obj.SS_NO,
					obj.CAR_FAMILY_CD,
					obj.QTY_DAY_M1,
					obj.QTY_DAY_M2,
					obj.QTY_DAY_M3,
					USER_ID = userid,
					obj.DOCK_CD_OLD,
					obj.CAR_CD_OLD
				};
				result = db.Fetch<dynamic>("NQC/NQCCalculation/SaveEditNQC", args);
			}
			finally
			{
				db.Close();
			}
			return result;
		}
	}
}