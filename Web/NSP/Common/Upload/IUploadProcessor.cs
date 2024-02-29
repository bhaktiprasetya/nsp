using System.IO;

namespace NSP.Common.Upload
{
    public interface IUploadProcessor
    {
        string Upload(Stream file);
    }
}
