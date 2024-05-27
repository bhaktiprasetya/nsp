using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NSPBatch.Common.Upload
{
    public struct Errinfo
    {
        public int err { get; set; } 
        public int col { get; set; } 
        public int row { get; set; } 
        public int icol { get; set; } 
        public string msg { get; set; } 
    }
}
