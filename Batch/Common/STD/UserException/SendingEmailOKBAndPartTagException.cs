using System;

namespace Common.STD.UserException
{
    public class SendingEmailOKBAndPartTagException : Exception
    {
        public SendingEmailOKBAndPartTagException()
        {

        }

        public SendingEmailOKBAndPartTagException(string message)
            : base(message)
        {

        }

        public SendingEmailOKBAndPartTagException(string message, Exception inner)
            : base(message, inner)
        {

        }
    }
}
