using System.Collections.Generic;
using Toyota.Common;
using Toyota.Common.Web.Platform;

namespace NSP.Controllers.Common
{
    internal class SSOSessionLookupListener : ILookupEventListener
    {
        private string id;

        public SSOSessionLookupListener(string id)
        {
            this.id = id;
        }

        public void LookupChanged(LookupEvent evt)
        {
            if (evt.Type == LookupEventType.Instance_Added || evt.Type == LookupEventType.Instance_Removed)
            {
                SSOSessionStorage.Instance.Save(id, evt.Broadcaster);
            }
        }

        public static void RemoveExistingInstance(ILookup lookup)
        {
            if (lookup == null)
            {
                return;
            }

            ILookupEventListener lookupEventListener = null;
            IList<ILookupEventListener> listeners = lookup.GetListeners();
            if (listeners == null)
            {
                return;
            }

            foreach (ILookupEventListener item in listeners)
            {
                if (item is SSOSessionLookupListener)
                {
                    lookupEventListener = item;
                    break;
                }
            }

            if (lookupEventListener != null)
            {
                lookup.RemoveEventListener(lookupEventListener);
            }
        }
    }
}

