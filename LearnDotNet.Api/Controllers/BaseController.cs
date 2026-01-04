using Microsoft.AspNetCore.Mvc;

namespace LearnDotNet.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected string CurrentUser
        {
            get
            {
                return "8618eb34-f6d1-4991-9b80-a49d447d1b29";
            }
        }
    }
}
