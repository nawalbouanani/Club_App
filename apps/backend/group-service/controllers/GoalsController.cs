using Microsoft.AspNetCore.Mvc;
using GroupService.Domain.Entities;
using GroupService.Domain.Interfaces;

namespace GroupService.Controllers
{
    [ApiController]
    [Route("api/groups/{groupId}/goals")]
    public class GoalsController : ControllerBase
    {
        private readonly IGoalRepository _repository;

        public GoalsController(IGoalRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int groupId)
        {
            var goals = await _repository.GetByGroupAsync(groupId);
            return Ok(goals);
        }

        [HttpGet("{goalId}")]
        public async Task<IActionResult> Get(int groupId, int goalId)
        {
            var goal = await _repository.GetByIdAsync(groupId, goalId);
            if (goal == null) return NotFound();
            return Ok(goal);
        }

        [HttpPost]
        public async Task<IActionResult> Post(int groupId, [FromBody] Goal goal)
        {
            goal.GroupId = groupId;
            var created = await _repository.CreateAsync(goal);
            return CreatedAtAction(nameof(Get), new { groupId, goalId = created.Id }, created);
        }

        [HttpPut("{goalId}")]
        public async Task<IActionResult> Put(int groupId, int goalId, [FromBody] Goal goal)
        {
            goal.Id = goalId;
            goal.GroupId = groupId;
            var updated = await _repository.UpdateAsync(goal);
            return Ok(updated);
        }
    }
}