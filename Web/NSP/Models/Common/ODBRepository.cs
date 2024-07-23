using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Models.Common
{
    public class ODBRepository
    {
        #region Singleton
        private static readonly ODBRepository instance = new ODBRepository();
        static ODBRepository()
        {

        }
        private ODBRepository()
        {

        }
        public static ODBRepository Instance
        {
            get
            {
                return instance;
            }
        }
        #endregion
        public string RegisterQueue(string functbatch, string functscreen, string username, string processid, string parameter, string company)
        {
            string msg = "";
            IDBContext db = DatabaseManager.Instance.GetContext("ODB");
            var d = db.Execute("Common/ODB/Queue", new
            {
                FunctBatch = functbatch,
                FunctScreen = functscreen,
                Username = username,
                ProcessId = processid,
                Parameter = parameter,
                Company = company
            });
            db.Close();
            msg = "DONE-" + processid;
            return msg;
        }
    }
}