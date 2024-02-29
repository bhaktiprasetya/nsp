using System;
using System.IO;

namespace NSP.Common.Upload
{
    public class CSVUploadProcessor : IUploadProcessor
    {
        private UploadConfig config;
        public CSVUploadProcessor(UploadConfig config)
        {
            this.config = config;
        }
        public string Upload(Stream file)
        {
            throw new NotImplementedException();
        }
    }
}