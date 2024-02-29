using System;

namespace NSP.Common.ExceptionHandler
{
    public class RefererException : Exception
    {
        public RefererException()
        {

        }

        public RefererException(string messages) : base(messages)
        {

        }
    }
}
