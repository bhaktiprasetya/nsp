using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NSPBatch.Common.Upload
{
    public enum Validaterr
    {
        None = 0, 
        Mandatory = 1,
        Length = 2,
        DataType = 3, 
        Format = 4, 
        System = 16, 
        Unknown = 255
    }
}
