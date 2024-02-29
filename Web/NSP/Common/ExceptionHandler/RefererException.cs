using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NSP.Common.ExceptionHandler
{
    public class RefererException:Exception
    {
      public RefererException()
        {

        }

    public RefererException(string messages) : base(messages)
        {

        }
    }
}
