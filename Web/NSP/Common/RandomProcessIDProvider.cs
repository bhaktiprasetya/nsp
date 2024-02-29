using System;

namespace NSP.Common
{
    public class RandomProcessIDProvider : IProcessIDProvider
    {
        public string GetProcessId()
        {
            Guid guid = Guid.NewGuid();
            return guid.ToString();
        }
    }
}