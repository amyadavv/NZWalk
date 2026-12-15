using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NZWalk.API.Controllers
{
    //api/walks
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        // POST: api/walks
        [HttpPost]
        public async Task<IActionResult> Create ()
        {

        }
    }
}
