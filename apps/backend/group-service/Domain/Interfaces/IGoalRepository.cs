using GroupService.Domain.Entities;

namespace GroupService.Domain.Interfaces
{
    public interface IGoalRepository
    {
        Task<Goal?> GetByIdAsync(int groupId, int goalId);
        Task<IEnumerable<Goal>> GetByGroupAsync(int groupId);
        Task<Goal> CreateAsync(Goal goal);
        Task<Goal> UpdateAsync(Goal goal);
    }
}