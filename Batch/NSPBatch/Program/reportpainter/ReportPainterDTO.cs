using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NSPBatch.ReportPainter
{
    class ReportPainterDTO
    {
        public int ProcessId { get; set; }
        public string UserId { get; set; }

        public int Result { get; set; }

        public string ReportPainterId { get; set; }
    }

    public class ReportPainterHeader
    {
        public string ReportPainterId { get; set; }
        public string Query { get; set; }
        public string ReportName { get; set; }
        public int Limit { get; set; }
    }

    public class ReportPainterDetail
    {
        public string ReportPainterId { get; set; }

        public string ParameterName { get; set; }
        public string VariableName { get; set; }

        public string MandatoryFlag { get; set; }
    }

}
