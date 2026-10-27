using NSP.Models.NQC.ProductionSchedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.NQC.ProductionSchedule
{
	public class ProductionScheduleRepository
	{
		#region Singleton
		private static readonly ProductionScheduleRepository instance = new ProductionScheduleRepository();
		static ProductionScheduleRepository()
		{

		}
		private ProductionScheduleRepository()
		{

		}
		public static ProductionScheduleRepository Instance
		{
			get
			{
				return instance;
			}
		}
		#endregion

		public IList<ProductionSchedule> Search(ProductionScheduleSearch param, long rowStart, long rowEnd)
		{
			IDBContext db = DatabaseManager.Instance.GetContext();
			IList<ProductionSchedule> Result;
			try
			{
				dynamic args = new
				{
					param.PROD_MONTH,
					param.PLANT_CD,
					RowStart = rowStart,
					RowEnd = rowEnd

				};

				Result = db.Fetch<ProductionSchedule>("NQC/ProductionSchedule/Search", args);
			}
			finally
			{
				db.Close();
			}
			return Result;
		}

		public int Count(ProductionScheduleSearch param)
		{
			IDBContext db = DatabaseManager.Instance.GetContext();
			int result;
			try
			{
				result = db.SingleOrDefault<int>("NQC/ProductionSchedule/Count",
				new
				{
					param.PROD_MONTH,
					param.PLANT_CD
				});
			}
			finally
			{
				db.Close();
			}
			return result;
		}
	}
}