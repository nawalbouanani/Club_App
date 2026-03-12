using Microsoft.AspNetCore.Mvc;
using GroupService.Data;
using GroupService.Models;

namespace GroupService.Controllers
{
    [ApiController]
    [Route("api/groups/{groupId}/goals")]
    public class GoalsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GoalsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public IActionResult Get(string id)
        {
            var goal = _context.Goals.Find(id);
            if  (goal == null)
            {
                return NotFound();
            }
            return Ok(goal);

        }

        [HttpPost]
        public IActionResult Post([FromBody] Goal goal)
        {
            _context.Goals.Add(goal);
            _context.SaveChanges();
            return Ok(goal);
            
        }

        [HttpPut("{id}")]
        public IActionResult Put(string id, [FromBody] Goal goal)
        {
            _context.Goals.Update(goal);
            _context.SaveChanges();
            return Ok(goal);
        }


        // aquí van los endpoints
    }
}