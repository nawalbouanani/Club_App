using Microsoft.AspNetCore.Mvc;
using GroupService.Data;
using GroupService.Models;

namespace GroupService.Controllers
{
    [ApiController]
    [Route("api/groups/{groupId}/users/{userId}/progress")]
    public class ProgressController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProgressController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public IActionResult Get(string id)
        {
            var progress = _context.Progress.Find(id);
            if  (progress == null)
            {
                return NotFound();
            }
            return Ok(progress);

        }

        [HttpPost]
        public IActionResult Post([FromBody] Progress progress)
        {
            _context.Progress.Add(progress);
            _context.SaveChanges();
            return Ok(progress);
            
        }


        // aquí van los endpoints
    }
}