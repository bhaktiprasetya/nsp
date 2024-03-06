using System;
using System.IO;

namespace NSPBatch.Common.Upload
{
    public class UploadMain
    {
        public void Upload(Stream file, string uploadConfigName)
        {
            //UploadConfig config = UploadConfigs.GetUploadConfig(uploadConfigName);
            UploadConfigH config = UploadConfigs.GetDbUploadConfig(uploadConfigName);
            IUploadProcessor processor = null;
            if (config.UploadType.ToUpper() == "XLSX")
            {
                processor = new XlsxUploadProcessor(config, "1", "test");
            }
            else
            {
                // processor = new CSVUploadProcessor(config);
            }

            try
            {
                processor.Upload(file);
            }
            catch (Exception e)
            {

                Console.WriteLine(e.ToString());
                throw e;
            }
        }

        /*public static void Main(string[] args)
        {
            string path = @"c:\temp\Test.xlsx";
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                UploadMain main = new UploadMain();
                main.Upload(fs, "test123.xml");
            }
           
        }*/
    }
}