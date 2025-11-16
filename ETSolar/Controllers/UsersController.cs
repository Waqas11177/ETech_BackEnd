using Microsoft.AspNetCore.Mvc;
using ETSolar.Data;
using ETSolar.Model;


namespace ETSolar.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly OracleDapperRepository _repo;
        public UsersController(OracleDapperRepository repo)
        {
            _repo = repo;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _repo.GetAllUsersAsync();
            return Ok(users);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(decimal id)
        {
            var user = await _repo.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] App_user user)
        {
            // Basic validation - ensure user id is provided; in real apps use DB sequence or identity
            if (user == null) return BadRequest();
            var rows = await _repo.CreateUserAsync(user);
            return CreatedAtAction(nameof(Get), new { id = user.USer_id }, user);
        }


        [HttpGet("{id}/rights")]
        public async Task<IActionResult> GetRights(decimal id)
        {
            var rights = await _repo.GetRightsByUserIdAsync(id);
            return Ok(rights);
        }
    }
}