namespace NSPJob.Common
{
    public class JobFailedException : Exception
    {
        public JobFailedException(string message) : base(message)
        {
        }
    }
}
