using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WEB_API_project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<string>> GetUsers()
        {
            return Ok(StaticDb.Users);
        }
        [HttpGet("{id}")]
        public ActionResult<string> GetUser(int id)
        {
            if (id < 0 || id >= StaticDb.Users.Count)
            {
                return NotFound();
            }
            return Ok(StaticDb.Users[id]);
        }

    }
}
