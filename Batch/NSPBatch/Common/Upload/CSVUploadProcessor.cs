using System;
using System.IO;

namespace NSPBatch.Common.Upload
{
    public class CSVUploadProcessor : IUploadProcessor
    {
        private UploadConfig config;
        public CSVUploadProcessor(UploadConfig config)
        {
            this.config = config;
        }
        public void Upload(Stream file)
        {
            throw new NotImplementedException();
        }
    }
}