using GroupService.Domain.Entities;

namespace GroupService.Domain.Interfaces
{
    public interface IProgressRepository
    {
        Task<Progress?> GetByIdAsync(int groupId, string userId);
        Task<Progress> CreateAsync(Progress progress);
    }
}