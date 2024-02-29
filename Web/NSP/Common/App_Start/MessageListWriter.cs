namespace NSP.Common.App_Start
{
    public class MessageListWriter
    {
        public static void write()
        {
            //UploadMain.Main(new string[] { });

            /*IEnumerable<MessageModel> messages = MessageRepository.Instance.GetAllMessage();
           
            //var output = JsonConvert.SerializeObject(messages.ToList());
            var rootFile = HostingEnvironment.MapPath("~/Content/Bootstrap4/common/ICS.messagelist.js");
            

            using (System.IO.StreamWriter file =
            new System.IO.StreamWriter(rootFile, false))
            {
                //file.WriteLine("var RCS = RCS || {};");
                //file.WriteLine("RCS.message = ");
                //file.Write(output);
                foreach(MessageModel m in messages)
                {
                    file.WriteLine("var " + m.MSG_ID + "=\"" + m.MSG_ID + ": " + m.MSG_TEXT.Replace("\"", "\\\"") + "\";");
                }
            }*/


        }
    }
}