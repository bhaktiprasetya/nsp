using Common.STD.Base;
using log4net;
using System;
using System.Collections.Generic;

namespace NSPBatch.Common
{
    class BatchTemplateMain : CSTDBaseReport
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(BatchTemplateMain));
        public override Dictionary<string, object> ExecuteReport(string processId, string functionId, string userId, string[] reportParameters, string userLocation)
        {


            Dictionary<String, Object> result = new Dictionary<string, object>();
            return result;
        }
    }
}
