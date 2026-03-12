using Microsoft.AspNetCore.Mvc;
using GroupService.Data;
using GroupService.Models;

namespace GroupService.Controllers
{
    [ApiController]
    [Route("api/groups/{groupId}/messages")]
    public class MessagesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MessagesController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpGet("{id}")]
        public IActionResult Get(string id)
        {
            var message = _context.Messages.Find(id);
            if  (message == null)
            {
                return NotFound();
            }
            return Ok(message);

        }

        [HttpPost]
        public IActionResult Post([FromBody] Message message)
        {
            _context.Messages.Add(message);
            _context.SaveChanges();
            return Ok(message);
            
        }

        [HttpPut("{id}")]
        public IActionResult Put(string id, [FromBody] Message message)
        {
            _context.Messages.Update(message);
            _context.SaveChanges();
            return Ok(message);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var message = _context.Messages.Find(id);
            if (message == null) return NotFound();
            _context.Messages.Remove(message);
            return NoContent();
        }


        // aquí van los endpoints
    }
}