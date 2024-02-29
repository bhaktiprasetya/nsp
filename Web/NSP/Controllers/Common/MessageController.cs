using System.Web.Http;

namespace NSP.Controllers.Common
{
    [RoutePrefix("Common/Message")]
    [Route("{action=index}")]
    public class MessageController : BaseController
    {
    }
}
