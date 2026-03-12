using Microsoft.AspNetCore.Mvc;
using GroupService.Data;
using GroupService.Models;

namespace GroupService.Controllers
{
    [ApiController]
    [Route("api/groups/{groupId}/users")]
    public class MembersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MembersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public IActionResult Get(string id)
        {
            var member = _context.Members.Find(id);
            if  (member == null)
            {
                return NotFound();
            }
            return Ok(member);

        }

        [HttpPost]
        public IActionResult Post([FromBody] Member member)
        {
            _context.Members.Add(member);
            _context.SaveChanges();
            return Ok(member);
            
        }

        [HttpPut("{id}")]
        public IActionResult Put(string id, [FromBody] Member member)
        {
            _context.Members.Update(member);
            _context.SaveChanges();
            return Ok(member);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var member = _context.Members.Find(id);
            if (member == null) return NotFound();
            _context.Members.Remove(member);
            return NoContent();
        }


        // aquí van los endpoints
    }
}