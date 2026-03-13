using Microsoft.AspNetCore.Mvc;
using GroupService.Domain.Entities;
using GroupService.Domain.Interfaces;

namespace GroupService.Controllers
{
    [ApiController]
    [Route("api/groups/{groupId}/messages")]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageRepository _repository;

        public MessagesController(IMessageRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int groupId)
        {
            var messages = await _repository.GetByGroupAsync(groupId);
            return Ok(messages);
        }

        [HttpGet("{messageId}")]
        public async Task<IActionResult> Get(int groupId, int messageId)
        {
            var message = await _repository.GetByIdAsync(groupId, messageId);
            if (message == null) return NotFound();
            return Ok(message);
        }

        [HttpPost]
        public async Task<IActionResult> Post(int groupId, [FromBody] Message message)
        {
            message.GroupId = groupId;
            var created = await _repository.CreateAsync(message);
            return CreatedAtAction(nameof(Get), new { groupId, messageId = created.Id }, created);
        }

        [HttpPut("{messageId}")]
        public async Task<IActionResult> Put(int groupId, int messageId, [FromBody] Message message)
        {
            message.Id = messageId;
            message.GroupId = groupId;
            var updated = await _repository.UpdateAsync(message);
            return Ok(updated);
        }

        [HttpDelete("{messageId}")]
        public async Task<IActionResult> Delete(int groupId, int messageId)
        {
            await _repository.DeleteAsync(groupId, messageId);
            return NoContent();
        }
    }
}