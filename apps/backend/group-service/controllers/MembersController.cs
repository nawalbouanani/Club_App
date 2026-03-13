using Microsoft.AspNetCore.Mvc;
using GroupService.Domain.Entities;
using GroupService.Domain.Interfaces;

namespace GroupService.Controllers
{
    [ApiController]
    [Route("api/groups/{groupId}/users")]
    public class MembersController : ControllerBase
    {
        private readonly IMemberRepository _repository;

        public MembersController(IMemberRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int groupId)
        {
            var members = await _repository.GetByGroupAsync(groupId);
            return Ok(members);
        }

        [HttpGet("{memberId}")]
        public async Task<IActionResult> Get(int groupId, int memberId)
        {
            var member = await _repository.GetByIdAsync(groupId, memberId);
            if (member == null) return NotFound();
            return Ok(member);
        }

        [HttpPost]
        public async Task<IActionResult> Post(int groupId, [FromBody] Member member)
        {
            member.GroupId = groupId;
            var created = await _repository.CreateAsync(member);
            return CreatedAtAction(nameof(Get), new { groupId, memberId = created.Id }, created);
        }

        [HttpPut("{memberId}")]
        public async Task<IActionResult> Put(int groupId, int memberId, [FromBody] Member member)
        {
            member.Id = memberId;
            member.GroupId = groupId;
            var updated = await _repository.UpdateAsync(member);
            return Ok(updated);
        }

        [HttpDelete("{memberId}")]
        public async Task<IActionResult> Delete(int groupId, int memberId)
        {
            await _repository.DeleteAsync(groupId, memberId);
            return NoContent();
        }
    }
}