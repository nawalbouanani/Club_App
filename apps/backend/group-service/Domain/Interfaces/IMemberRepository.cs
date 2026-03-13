using GroupService.Domain.Entities;

namespace GroupService.Domain.Interfaces
{
    public interface IMemberRepository
    {
        Task<Member?> GetByIdAsync(int groupId, int memberId);
        Task<IEnumerable<Member>> GetByGroupAsync(int groupId);
        Task<Member> CreateAsync(Member member);
        Task<Member> UpdateAsync(Member member);
        Task DeleteAsync(int groupId, int memberId);
    }
}