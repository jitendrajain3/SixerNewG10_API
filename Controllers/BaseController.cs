using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace BigBossClone.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors]
    public class BaseController : ControllerBase
    {

    }
}
