using Microsoft.AspNetCore.Mvc;
using GroupService.Data;
using GroupService.Models;

namespace GroupService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GroupsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GroupsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public IActionResult Get(string id)
        {
            var group = _context.Groups.Find(id);
            if  (group == null)
            {
                return NotFound();
            }
            return Ok(group);

        }

        [HttpPost]
        public IActionResult Post([FromBody] Group group)
        {
            _context.Groups.Add(group);
            _context.SaveChanges();
            return Ok(group);
            
        }

        [HttpPut("{id}")]
        public IActionResult Put(string id, [FromBody] Group group)
        {
            _context.Groups.Update(group);
            _context.SaveChanges();
            return Ok(group);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var group = _context.Groups.Find(id);
            if (group == null) return NotFound();
            _context.Groups.Remove(group);
            return NoContent();
        }


        // aquí van los endpoints
    }
}