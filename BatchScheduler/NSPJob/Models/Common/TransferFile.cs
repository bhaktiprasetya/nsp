using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace NSPJob.Models.Common
{

    public class SendICSRes
    {
        public string isResult { get; set; }
    }

    public class FormFile
    {
        public string Name { get; set; }

        public string ContentType { get; set; }

        public string FilePath { get; set; }

        public Stream Stream { get; set; }
    }

    public class response
    {
        public string PROCESS_ID { get; set; }
        public string MESSAGE_TEXT { get; set; }
    }
}
