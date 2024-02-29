using System;
using System.Collections.Generic;
using System.Linq;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Common
{
    public class MessageRepository
    {

        #region Singleton
        private static readonly MessageRepository instance = new MessageRepository();
        static MessageRepository()
        {

        }
        private MessageRepository()
        {

        }
        public static MessageRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion
        public IEnumerable<MessageModel> GetMessage(string p_MSG_ID)
        {
            IEnumerable<MessageModel> Message = null;
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                Message = db.Fetch<MessageModel>("Common/Message/Search", new { MSG_ID = p_MSG_ID });
            }
            catch (Exception)
            {
            }
            db.Close();

            return Message;
        }

        public IEnumerable<MessageModel> GetAllMessage()
        {
            IEnumerable<MessageModel> Message = null;
            IDBContext db = DatabaseManager.Instance.GetContext();
            try
            {
                Message = db.Fetch<MessageModel>("Common/Message/SearchAll");
            }
            catch (Exception)
            {
            }
            db.Close();

            return Message;
        }

        public string getTextMessage(string p_MSG_ID, params object[] msgParam)
        {
            string msg = "no message defined";
            try
            {
                var message = this.GetMessage(p_MSG_ID);
                msg = message.ToArray()[0].MSG_TEXT;
                if (msgParam != null)
                {
                    if (msgParam.Count() > 0)
                    {
                        msg = String.Format(msg, msgParam);

                    }
                }
                msg = p_MSG_ID + ": " + msg;

            }
            catch (Exception)
            {

            }
            return msg;
        }


    }
}