using Microsoft.AspNetCore.Mvc;
using GroupService.Domain.Entities;
using GroupService.Domain.Interfaces;

namespace GroupService.Controllers
{
    [ApiController]
    [Route("api/groups/{groupId}/users/{userId}/progress")]
    public class ProgressController : ControllerBase
    {
        private readonly IProgressRepository _repository;

        public ProgressController(IProgressRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get(int groupId, string userId)
        {
            var progress = await _repository.GetByIdAsync(groupId, userId);
            if (progress == null) return NotFound();
            return Ok(progress);
        }

        [HttpPost]
        public async Task<IActionResult> Post(int groupId, string userId, [FromBody] Progress progress)
        {
            progress.GroupId = groupId;
            progress.UserId = userId;
            var created = await _repository.CreateAsync(progress);
            return Ok(created);
        }
    }
}