using System.IO;

namespace NSPBatch.Common.Upload
{
    public interface IUploadProcessor
    {
        void Upload(Stream file);
    }
}
