using System.IO;

namespace RSCBatch.Common.Upload
{
    public interface IUploadProcessor
    {
        void Upload(Stream file);
    }
}
